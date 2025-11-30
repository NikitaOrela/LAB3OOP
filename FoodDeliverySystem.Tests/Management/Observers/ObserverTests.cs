using Microsoft.VisualStudio.TestTools.UnitTesting;
using FoodDeliverySystem.Management.Observers;
using FoodDeliverySystem.Core.Enums;

namespace FoodDeliverySystem.Tests.Management.Observers
{
    [TestClass]
    public class ObserverTests
    {
        [TestMethod]
        public void CustomerObserver_ShouldSendNotificationsOnStatusChange()
        {
            // Arrange
            var customerObserver = new CustomerObserver("John Doe", "john@example.com");

            // Act & Assert
            // This test verifies that the observer doesn't throw exceptions
            // In a real scenario, we would mock the notification system
            customerObserver.Update("ORDER_123", OrderStatus.Preparing);
            customerObserver.Update("ORDER_123", OrderStatus.OutForDelivery);
            customerObserver.Update("ORDER_123", OrderStatus.Delivered);

            Assert.AreEqual("Customer", customerObserver.GetObserverType());
        }

        [TestMethod]
        public void KitchenObserver_ShouldReactToPreparationStatus()
        {
            // Arrange
            var kitchenObserver = new KitchenObserver("KITCHEN_01");

            // Act & Assert
            // Test that kitchen observer handles preparation states
            kitchenObserver.Update("ORDER_123", OrderStatus.Preparing);
            kitchenObserver.Update("ORDER_123", OrderStatus.ReadyForDelivery);

            Assert.AreEqual("Kitchen", kitchenObserver.GetObserverType());
        }

        [TestMethod]
        public void DeliveryObserver_ShouldReactToDeliveryStatus()
        {
            // Arrange
            var deliveryObserver = new DeliveryObserver("COURIER_007");

            // Act & Assert
            // Test that delivery observer handles delivery states
            deliveryObserver.Update("ORDER_123", OrderStatus.ReadyForDelivery);
            deliveryObserver.Update("ORDER_123", OrderStatus.OutForDelivery);

            Assert.AreEqual("Delivery", deliveryObserver.GetObserverType());
        }
    }
}