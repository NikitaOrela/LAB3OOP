using Microsoft.VisualStudio.TestTools.UnitTesting;
using FoodDeliverySystem.Core.Builders;
using FoodDeliverySystem.Core.Entities;
using FoodDeliverySystem.Core.Enums;
using FoodDeliverySystem.Services.Decorators;

namespace FoodDeliverySystem.Tests.Services.Decorators
{
    [TestClass]
    public class DecoratorTests
    {
        [TestMethod]
        public void ExpressDeliveryDecorator_ShouldAddDeliveryFee()
        {
            // Arrange
            var basicOrder = new OrderBuilder()
                .SetCustomer("Test", "Address")
                .AddItem(new MenuItem("ITEM1", "Item", 20.0m, "Test", "Desc", 5))
                .Build();

            // Act
            var expressOrder = new ExpressDeliveryDecorator(basicOrder, 5.0m);
            decimal total = expressOrder.CalculateTotal();

            // Assert
            Assert.AreEqual(25.0m, total); // 20 + 5 = 25
        }

        [TestMethod]
        public void GiftWrapDecorator_ShouldAddGiftWrapFee()
        {
            // Arrange
            var basicOrder = new OrderBuilder()
                .SetCustomer("Test", "Address")
                .AddItem(new MenuItem("ITEM1", "Item", 15.0m, "Test", "Desc", 5))
                .Build();

            // Act
            var giftOrder = new GiftWrapDecorator(basicOrder, 3.0m);
            decimal total = giftOrder.CalculateTotal();

            // Assert
            Assert.AreEqual(18.0m, total); // 15 + 3 = 18
        }

        [TestMethod]
        public void InsuranceDecorator_ShouldAddInsurancePercentage()
        {
            // Arrange
            var basicOrder = new OrderBuilder()
                .SetCustomer("Test", "Address")
                .AddItem(new MenuItem("ITEM1", "Item", 100.0m, "Test", "Desc", 5))
                .Build();

            // Act
            var insuredOrder = new InsuranceDecorator(basicOrder, 0.05m);
            decimal total = insuredOrder.CalculateTotal();

            // Assert
            Assert.AreEqual(105.0m, total); // 100 + (100 * 0.05) = 105
        }

        [TestMethod]
        public void MultipleDecorators_ShouldApplyAllFees()
        {
            // Arrange
            var basicOrder = new OrderBuilder()
                .SetCustomer("Test", "Address")
                .AddItem(new MenuItem("ITEM1", "Item", 50.0m, "Test", "Desc", 5))
                .Build();

            // Act
            var expressOrder = new ExpressDeliveryDecorator(basicOrder, 5.0m);
            var giftOrder = new GiftWrapDecorator(expressOrder, 3.0m);
            var insuredOrder = new InsuranceDecorator(giftOrder, 0.05m);
            decimal total = insuredOrder.CalculateTotal();

            // Assert
            // 50 (base) + 5 (express) + 3 (gift) + (58 * 0.05 insurance) = 50+5+3+2.9=60.9
            Assert.AreEqual(60.9m, total);
        }
    }
}