using FoodDeliverySystem.Core.Builders;
using FoodDeliverySystem.Core.Entities;
using FoodDeliverySystem.Core.Enums;
using FoodDeliverySystem.Management;
using FoodDeliverySystem.Management.Strategies;
using FoodDeliverySystem.Management.Observers;
using FoodDeliverySystem.Services.Decorators;
using FoodDeliverySystem.Services.Commands;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Food Delivery System ===\n");
        
        // Демонстрация 1: Создание заказа через Builder
        DemonstrateOrderBuilder();
        
        // Демонстрация 2: Система состояний и наблюдателей
        DemonstrateStateAndObservers();
        
        // Демонстрация 3: Стратегии ценообразования
        DemonstratePricingStrategies();
        
        // Демонстрация 4: Декораторы для дополнительных услуг
        DemonstrateDecorators();
        
        // Демонстрация 5: Команды для управления заказами
        DemonstrateCommands();
    }
    
    static void DemonstrateOrderBuilder()
    {
        Console.WriteLine("=== 1. Order Builder Pattern ===\n");
        
        // Создаем элементы меню
        var pizza = new MenuItem("PIZ001", "Margherita Pizza", 12.99m, "Pizza", "Classic tomato and cheese", 15);
        var pasta = new MenuItem("PAS001", "Spaghetti Carbonara", 10.50m, "Pasta", "Creamy pasta with bacon", 12);
        var salad = new MenuItem("SAL001", "Caesar Salad", 8.75m, "Salad", "Fresh salad with dressing", 8);
        
        pizza.SetQuantity(2);
        pasta.SetQuantity(1);
        
        // Используем Builder для создания заказа
        var order = new OrderBuilder()
            .SetCustomer("John Doe", "123 Main St, Cityville")
            .SetOrderType(OrderType.Express)
            .SetPaymentMethod(PaymentMethod.CreditCard)
            .AddItem(pizza)
            .AddItem(pasta)
            .AddItem(salad)
            .SetSpecialInstructions("No onions, please knock on the door")
            .WithCustomId("ORDER_001")
            .Build();
            
        Console.WriteLine(order.GetOrderSummary());
        Console.WriteLine();
    }
    
    static void DemonstrateStateAndObservers()
    {
        Console.WriteLine("=== 2. State and Observer Patterns ===\n");
        
        var order = new OrderBuilder()
            .SetCustomer("Alice Smith", "456 Oak Ave")
            .SetOrderType(OrderType.Standard)
            .Build();
            
        var pricingStrategy = new StandardPricingStrategy();
        var orderManager = new OrderManager(order, pricingStrategy);
        
        // Добавляем наблюдателей
        orderManager.AddObserver(new CustomerObserver("Alice Smith", "alice@email.com"));
        orderManager.AddObserver(new KitchenObserver("KITCHEN_01"));
        orderManager.AddObserver(new DeliveryObserver("COURIER_007"));
        
        Console.WriteLine("Processing order...");
        orderManager.ProcessOrder();
        
        Console.WriteLine($"\nFinal Order Details:\n{orderManager.GetOrderDetails()}\n");
    }
    
    static void DemonstratePricingStrategies()
    {
        Console.WriteLine("=== 3. Pricing Strategy Pattern ===\n");
        
        var order = new OrderBuilder()
            .SetCustomer("Bob Wilson", "789 Pine Rd")
            .AddItem(new MenuItem("PIZ002", "Pepperoni Pizza", 14.99m, "Pizza", "Pepperoni and cheese", 18))
            .AddItem(new MenuItem("BEV001", "Cola", 2.50m, "Beverage", "Cold refreshment", 2))
            .Build();
            
        // Тестируем разные стратегии ценообразования
        var standardPricing = new StandardPricingStrategy();
        var premiumPricing = new PremiumPricingStrategy();
        
        var standardManager = new OrderManager(order, standardPricing);
        var premiumManager = new OrderManager(order, premiumPricing);
        
        decimal standardPrice = standardManager.CalculateFinalPrice("Regular", 150);
        decimal premiumPrice = premiumManager.CalculateFinalPrice("Premium", 150);
        
        Console.WriteLine($"Standard Pricing: {standardPrice:C}");
        Console.WriteLine($"Premium Pricing: {premiumPrice:C}");
        Console.WriteLine($"Savings with Premium: {(standardPrice - premiumPrice):C}\n");
    }
    
    static void DemonstrateDecorators()
    {
        Console.WriteLine("=== 4. Decorator Pattern ===\n");
        
        var basicOrder = new OrderBuilder()
            .SetCustomer("Carol Brown", "321 Elm St")
            .AddItem(new MenuItem("BUR001", "Cheeseburger", 9.99m, "Burger", "Beef patty with cheese", 10))
            .Build();
            
        Console.WriteLine("Basic Order:");
        Console.WriteLine(basicOrder.GetOrderSummary());
        Console.WriteLine($"Total: {basicOrder.CalculateTotal():C}\n");
        
        // Добавляем декораторы
        var expressOrder = new ExpressDeliveryDecorator(basicOrder);
        var giftOrder = new GiftWrapDecorator(expressOrder);
        var insuredOrder = new InsuranceDecorator(giftOrder);
        
        Console.WriteLine("Enhanced Order with Decorators:");
        Console.WriteLine(insuredOrder.GetOrderSummary());
        Console.WriteLine();
    }
    
    static void DemonstrateCommands()
    {
        Console.WriteLine("=== 5. Command Pattern ===\n");
        
        var order = new OrderBuilder()
            .SetCustomer("David Lee", "654 Maple Dr")
            .Build();
            
        var commandInvoker = new CommandInvoker();
        var pizza = new MenuItem("PIZ003", "Hawaiian Pizza", 13.99m, "Pizza", "Ham and pineapple", 16);
        var pasta = new MenuItem("PAS002", "Lasagna", 11.25m, "Pasta", "Layered pasta dish", 20);
        
        // Выполняем команды
        commandInvoker.ExecuteCommand(new AddItemCommand(order, pizza));
        commandInvoker.ExecuteCommand(new AddItemCommand(order, pasta));
        commandInvoker.ExecuteCommand(new UpdateStatusCommand(order, OrderStatus.Preparing));
        
        Console.WriteLine("\nCommand History:");
        commandInvoker.ShowCommandHistory();
        
        Console.WriteLine("\nUndoing last command...");
        commandInvoker.Undo();
        
        Console.WriteLine("\nFinal Order Status:");
        Console.WriteLine(order.GetOrderSummary());
    }
}