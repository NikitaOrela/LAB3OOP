using FoodDeliverySystem.Core.Interfaces;

namespace FoodDeliverySystem.Management.Strategies
{
    public class PremiumPricingStrategy : IPricingStrategy
    {
        public decimal CalculateFinalPrice(decimal basePrice, int itemCount, string customerType)
        {
            decimal price = basePrice;
            
            // Премиум стратегия предлагает лучшие скидки
            if (customerType == "Regular")
            {
                price *= 0.90m; // 10% скидка
            }
            else if (customerType == "VIP")
            {
                price *= 0.85m; // 15% скидка
            }
            else if (customerType == "Premium")
            {
                price *= 0.80m; // 20% скидка
            }

            // Дополнительная скидка за объем
            if (itemCount > 5)
            {
                price *= 0.95m; // Дополнительные 5%
            }

            return Math.Round(price, 2);
        }

        public decimal ApplyDiscounts(decimal subtotal, int loyaltyPoints)
        {
            decimal discount = 0;
            
            // Более щедрая программа лояльности
            if (loyaltyPoints >= 50)
            {
                // Исправлено: используем decimal для точного расчета
                decimal pointsDiscount = Math.Min((decimal)loyaltyPoints / 50 * 0.01m, 0.30m);
                discount = subtotal * pointsDiscount;
            }

            decimal finalAmount = subtotal - discount;
            return Math.Round(finalAmount, 2);
        }

        public decimal CalculateDeliveryFee(decimal orderAmount, string deliveryType)
        {
            // Премиум клиенты получают лучшие условия доставки
            decimal fee = 0;
            
            switch (deliveryType)
            {
                case "Standard":
                    fee = orderAmount < 30 ? 3.00m : 0.00m;
                    break;
                case "Express":
                    fee = 5.00m;
                    break;
                case "Scheduled":
                    fee = 1.50m;
                    break;
                case "Subscription":
                    fee = 0.00m;
                    break;
            }

            return fee;
        }
    }
}
