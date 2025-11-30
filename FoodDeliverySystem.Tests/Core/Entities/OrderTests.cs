using Microsoft.VisualStudio.TestTools.UnitTesting;
using FoodDeliverySystem.Core.Entities;
using FoodDeliverySystem.Core.Enums;

namespace FoodDeliverySystem.Tests.Core.Entities
{
    [TestClass]
    public class OrderTests
    {
        [TestMethod]
        public void Order_ShouldAddAndRemoveItemsCorrectly()
        {
            // Arrange
            var order = new Order("TEST_001", "John", "123 St", OrderType.Standard, PaymentMethod.Cash);
            var item1 = new MenuItem("ITEM1", "Item 1", 10.0m, "Test", "Desc", 5);
            var item2 = new MenuItem("ITEM2", "Item 2", 15.0m, "Test", "Desc", 5);

            // Act
            order.AddItem(item1);
            order.AddItem(item2);
            order.RemoveItem("ITEM1");

            // Assert
            Assert.AreEqual(1, order.GetItemCount());
        }

        [TestMethod]
        public void Order_ShouldCalculateTotalCorrectly()
        {
            // Arrange
            var order = new Order("TEST_001", "John", "123 St", OrderType.Standard, PaymentMethod.Cash);
            var item1 = new MenuItem("ITEM1", "Item 1", 10.0m, "Test", "Desc", 5);
            var item2 = new MenuItem("ITEM2", "Item 2", 15.0m, "Test", "Desc", 5);

            item1.SetQuantity(2);

            // Act
            order.AddItem(item1);
            order.AddItem(item2);
            decimal total = order.CalculateTotal();

            // Assert
            Assert.AreEqual(35.0m, total); // (10 * 2) + 15 = 35
        }

        [TestMethod]
        public void Order_ShouldUpdateStatusCorrectly()
        {
            // Arrange
            var order = new Order("TEST_001", "John", "123 St", OrderType.Standard, PaymentMethod.Cash);

            // Act
            order.UpdateStatus(OrderStatus.Preparing);

            // Assert
            Assert.AreEqual(OrderStatus.Preparing, order.Status);
        }

        [TestMethod]
        public void Order_ShouldGenerateCompleteOrderSummary()
        {
            // Arrange
            var order = new Order("TEST_001", "John Doe", "123 Main St", OrderType.Express, PaymentMethod.CreditCard);
            var item = new MenuItem("PIZ001", "Pizza", 12.99m, "Main", "Delicious", 15);

            // Act
            order.AddItem(item);
            order.SetSpecialInstructions("No onions");
            string summary = order.GetOrderSummary();

            // Assert
            Assert.IsTrue(summary.Contains("TEST_001"));
            Assert.IsTrue(summary.Contains("John Doe"));
            Assert.IsTrue(summary.Contains("Express"));
            Assert.IsTrue(summary.Contains("No onions"));
            Assert.IsTrue(summary.Contains("Pizza"));
            Assert.IsTrue(summary.Contains("12.99"));
        }
    }
}