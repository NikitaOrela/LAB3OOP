using Microsoft.VisualStudio.TestTools.UnitTesting;
using FoodDeliverySystem.Management.Strategies;

namespace FoodDeliverySystem.Tests.Management.Strategies
{
    [TestClass]
    public class PricingStrategyTests
    {
        [TestMethod]
        public void StandardPricingStrategy_ShouldApplyCustomerDiscounts()
        {
            // Arrange
            var strategy = new StandardPricingStrategy();

            // Act
            decimal regularPrice = strategy.CalculateFinalPrice(100.0m, 1, "Regular");
            decimal vipPrice = strategy.CalculateFinalPrice(100.0m, 1, "VIP");
            decimal newCustomerPrice = strategy.CalculateFinalPrice(100.0m, 1, "New");

            // Assert
            Assert.AreEqual(95.0m, regularPrice); // 5% discount
            Assert.AreEqual(90.0m, vipPrice);     // 10% discount
            Assert.AreEqual(100.0m, newCustomerPrice); // No discount
        }

        [TestMethod]
        public void PremiumPricingStrategy_ShouldApplyBetterDiscounts()
        {
            // Arrange
            var strategy = new PremiumPricingStrategy();

            // Act
            decimal regularPrice = strategy.CalculateFinalPrice(100.0m, 1, "Regular");
            decimal vipPrice = strategy.CalculateFinalPrice(100.0m, 1, "VIP");
            decimal premiumPrice = strategy.CalculateFinalPrice(100.0m, 1, "Premium");

            // Assert
            Assert.AreEqual(90.0m, regularPrice);  // 10% discount
            Assert.AreEqual(85.0m, vipPrice);      // 15% discount
            Assert.AreEqual(80.0m, premiumPrice);  // 20% discount
        }

        [TestMethod]
        public void StandardPricingStrategy_ShouldApplyLoyaltyDiscounts()
        {
            // Arrange
            var strategy = new StandardPricingStrategy();

            // Act
            decimal noPoints = strategy.ApplyDiscounts(100.0m, 50);
            decimal somePoints = strategy.ApplyDiscounts(100.0m, 150);
            decimal maxPoints = strategy.ApplyDiscounts(100.0m, 2500);

            // Assert
            Assert.AreEqual(100.0m, noPoints);     // No discount under 100 points
            Assert.AreEqual(98.50m, somePoints);   // 1.5% discount (150/100 * 1%) = 1.5
            Assert.AreEqual(80.0m, maxPoints);     // Max 20% discount
        }

        [TestMethod]
        public void PremiumPricingStrategy_ShouldApplyBetterLoyaltyDiscounts()
        {
            // Arrange
            var strategy = new PremiumPricingStrategy();

            // Act
            decimal noPoints = strategy.ApplyDiscounts(100.0m, 25);
            decimal somePoints = strategy.ApplyDiscounts(100.0m, 100);
            decimal maxPoints = strategy.ApplyDiscounts(100.0m, 2000);

            // Assert
            Assert.AreEqual(100.0m, noPoints);     // No discount under 50 points
            Assert.AreEqual(98.00m, somePoints);   // 2% discount (100/50 * 1%) = 2%
            Assert.AreEqual(70.0m, maxPoints);     // Max 30% discount
        }

        [TestMethod]
        public void StandardPricingStrategy_ShouldCalculateDeliveryFees()
        {
            // Arrange
            var strategy = new StandardPricingStrategy();

            // Act
            decimal standardSmall = strategy.CalculateDeliveryFee(40.0m, "Standard");
            decimal standardLarge = strategy.CalculateDeliveryFee(60.0m, "Standard");
            decimal express = strategy.CalculateDeliveryFee(100.0m, "Express");
            decimal scheduled = strategy.CalculateDeliveryFee(100.0m, "Scheduled");
            decimal subscription = strategy.CalculateDeliveryFee(100.0m, "Subscription");

            // Assert
            Assert.AreEqual(5.00m, standardSmall);
            Assert.AreEqual(2.50m, standardLarge);
            Assert.AreEqual(10.00m, express);
            Assert.AreEqual(3.00m, scheduled);
            Assert.AreEqual(0.00m, subscription);
        }

        [TestMethod]
        public void PremiumPricingStrategy_ShouldCalculateBetterDeliveryFees()
        {
            // Arrange
            var strategy = new PremiumPricingStrategy();

            // Act
            decimal standardSmall = strategy.CalculateDeliveryFee(25.0m, "Standard");
            decimal standardLarge = strategy.CalculateDeliveryFee(35.0m, "Standard");
            decimal express = strategy.CalculateDeliveryFee(100.0m, "Express");
            decimal scheduled = strategy.CalculateDeliveryFee(100.0m, "Scheduled");

            // Assert
            Assert.AreEqual(3.00m, standardSmall);
            Assert.AreEqual(0.00m, standardLarge);
            Assert.AreEqual(5.00m, express);
            Assert.AreEqual(1.50m, scheduled);
        }
    }
}
