using Microsoft.VisualStudio.TestTools.UnitTesting;
using FoodDeliverySystem.Core.Entities;

namespace FoodDeliverySystem.Tests.Core.Entities
{
    [TestClass]
    public class MenuItemTests
    {
        [TestMethod]
        public void MenuItem_ShouldCalculatePriceCorrectly()
        {
            // Arrange
            var item = new MenuItem("TEST", "Test Item", 10.0m, "Test", "Test Description", 5);

            // Act
            item.SetQuantity(3);
            decimal totalPrice = item.CalculatePrice();

            // Assert
            Assert.AreEqual(30.0m, totalPrice); // 10.0 * 3 = 30.0
        }

        [TestMethod]
        public void MenuItem_ShouldHandleZeroQuantity()
        {
            // Arrange
            var item = new MenuItem("TEST", "Test Item", 10.0m, "Test", "Test Description", 5);

            // Act
            item.SetQuantity(0);
            decimal totalPrice = item.CalculatePrice();

            // Assert
            Assert.AreEqual(10.0m, totalPrice); // Should default to 1
            Assert.AreEqual(1, item.Quantity);
        }

        [TestMethod]
        public void MenuItem_ShouldGenerateCorrectDescription()
        {
            // Arrange
            var item = new MenuItem("TEST", "Test Pizza", 15.50m, "Pizza", "Delicious pizza", 20);

            // Act
            string description = item.GetDescription();

            // Assert
            Assert.IsTrue(description.Contains("Test Pizza"));
            Assert.IsTrue(description.Contains("15.50"));
        }
    }
}