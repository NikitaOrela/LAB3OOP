using Microsoft.VisualStudio.TestTools.UnitTesting;
using FoodDeliverySystem.Core.Builders;
using FoodDeliverySystem.Core.Entities;
using FoodDeliverySystem.Core.Enums;
using FoodDeliverySystem.Management;
using FoodDeliverySystem.Management.Strategies;
using FoodDeliverySystem.Management.Observers;
using FoodDeliverySystem.Management.States;

namespace FoodDeliverySystem.Tests.Management
{
    [TestClass]
    public class OrderManagerTests
    {
        [TestMethod]
        public void OrderManager_ShouldInitializeWithCorrectState()
        {
            // Arrange
            var order = new OrderBuilder()
                .SetCustomer("Test", "Address")
                .Build();
                
            var pricingStrategy = new StandardPricingStrategy();

            // Act
            var manager = new OrderManager(order, pricingStrategy);

            // Assert
            Assert.AreEqual(OrderStatus.Pending, order.Status);
        }

        [TestMethod]
        public void OrderManager_ShouldAddAndRemoveObservers()
        {
            // Arrange
            var order = new OrderBuilder()
                .SetCustomer("Test", "Address")
                .Build();
                
            var pricingStrategy = new StandardPricingStrategy();
            var manager = new OrderManager(order, pricingStrategy);
            var observer = new CustomerObserver("John", "john@test.com");

            // Act
            manager.AddObserver(observer);
            manager.RemoveObserver(observer);

            // Assert
            // Test passes if no exception is thrown
            Assert.IsTrue(true);
        }

        [TestMethod]
        public void OrderManager_ShouldCalculateFinalPrice()
        {
            // Arrange
            var order = new OrderBuilder()
                .SetCustomer("Test", "Address")
                .AddItem(new MenuItem("ITEM1", "Item", 50.0m, "Test", "Desc", 5))
                .Build();
                
            var pricingStrategy = new StandardPricingStrategy();
            var manager = new OrderManager(order, pricingStrategy);

            // Act
            decimal finalPrice = manager.CalculateFinalPrice("Regular", 100);

            // Assert
            Assert.IsTrue(finalPrice > 0);
        }

        [TestMethod]
        public void OrderManager_ShouldProcessValidStateTransitions()
        {
            // Arrange
            var order = new OrderBuilder()
                .SetCustomer("Test", "Address")
                .Build();
                
            var pricingStrategy = new StandardPricingStrategy();
            var manager = new OrderManager(order, pricingStrategy);

            // Act & Assert
            bool transition1 = manager.TransitionToState(new PreparingState());
            bool transition2 = manager.TransitionToState(new ReadyForDeliveryState());

            Assert.IsTrue(transition1);
            Assert.IsTrue(transition2);
        }

        [TestMethod]
        public void OrderManager_ShouldRejectInvalidStateTransitions()
        {
            // Arrange
            var order = new OrderBuilder()
                .SetCustomer("Test", "Address")
                .Build();
                
            var pricingStrategy = new StandardPricingStrategy();
            var manager = new OrderManager(order, pricingStrategy);

            // Act
            bool transition = manager.TransitionToState(new DeliveredState());

            // Assert
            Assert.IsFalse(transition);
        }
    }
}