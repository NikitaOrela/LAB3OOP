using Microsoft.VisualStudio.TestTools.UnitTesting;
using FoodDeliverySystem.Core.Builders;
using FoodDeliverySystem.Core.Entities;
using FoodDeliverySystem.Core.Enums;

namespace FoodDeliverySystem.Tests.Core.Builders
{
    [TestClass]
    public class OrderBuilderTests
    {
        [TestMethod]
        public void OrderBuilder_ShouldCreateOrderWithCorrectProperties()
        {
            // Arrange & Act
            var order = new OrderBuilder()
                .SetCustomer("John Doe", "123 Main St")
                .SetOrderType(OrderType.Express)
                .SetPaymentMethod(PaymentMethod.CreditCard)
                .SetSpecialInstructions("No onions please")
                .Build();

            // Assert
            Assert.AreEqual("John Doe", order.CustomerName);
            Assert.AreEqual("123 Main St", order.DeliveryAddress);
            Assert.AreEqual(OrderType.Express, order.OrderType);
            Assert.AreEqual(PaymentMethod.CreditCard, order.PaymentMethod);
            Assert.AreEqual("No onions please", order.SpecialInstructions);
            Assert.AreEqual(OrderStatus.Pending, order.Status);
        }

        [TestMethod]
        public void OrderBuilder_ShouldGenerateUniqueOrderId()
        {
            // Arrange & Act
            var order1 = new OrderBuilder()
                .SetCustomer("Customer1", "Address1")
                .Build();

            var order2 = new OrderBuilder()
                .SetCustomer("Customer2", "Address2")
                .Build();

            // Assert
            Assert.IsFalse(string.IsNullOrEmpty(order1.OrderId));
            Assert.IsFalse(string.IsNullOrEmpty(order2.OrderId));
            Assert.AreNotEqual(order1.OrderId, order2.OrderId);
        }

        [TestMethod]
        public void OrderBuilder_ShouldAllowCustomOrderId()
        {
            // Arrange & Act
            var order = new OrderBuilder()
                .SetCustomer("Test", "Address")
                .WithCustomId("CUSTOM_123")
                .Build();

            // Assert
            Assert.AreEqual("CUSTOM_123", order.OrderId);
        }

        [TestMethod]
        public void OrderBuilder_ShouldAddItemsToOrder()
        {
            // Arrange
            var pizza = new MenuItem("PIZ001", "Pizza", 12.99m, "Main", "Delicious", 15);
            var drink = new MenuItem("DRK001", "Cola", 2.50m, "Beverage", "Refreshing", 2);

            // Act
            var order = new OrderBuilder()
                .SetCustomer("Test", "Address")
                .AddItem(pizza)
                .AddItem(drink)
                .Build();

            // Assert
            Assert.AreEqual(2, order.GetItemCount());
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void OrderBuilder_ShouldThrowExceptionWhenMissingRequiredFields()
        {
            // Arrange & Act
            var order = new OrderBuilder().Build();

            // Assert - Exception expected
        }
    }
}