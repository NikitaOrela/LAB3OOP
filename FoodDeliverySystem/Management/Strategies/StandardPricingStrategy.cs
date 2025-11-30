using FoodDeliverySystem.Core.Interfaces;

namespace FoodDeliverySystem.Management.Strategies
{
    public class StandardPricingStrategy : IPricingStrategy
    {
        public decimal CalculateFinalPrice(decimal basePrice, int itemCount, string customerType)
        {
            decimal price = basePrice;
            
            // Скидка для постоянных клиентов
            if (customerType == "Regular")
            {
                price *= 0.95m; // 5% скидка
            }
            else if (customerType == "VIP")
            {
                price *= 0.90m; // 10% скидка
            }

            return Math.Round(price, 2);
        }

        public decimal ApplyDiscounts(decimal subtotal, int loyaltyPoints)
        {
            decimal discount = 0;
            
            // Каждые 100 баллов лояльности = 1% скидки, максимум 20%
            if (loyaltyPoints >= 100)
            {
                // Исправлено: используем decimal для точного расчета
                decimal pointsDiscount = Math.Min((decimal)loyaltyPoints / 100 * 0.01m, 0.20m);
                discount = subtotal * pointsDiscount;
            }

            decimal finalAmount = subtotal - discount;
            return Math.Round(finalAmount, 2);
        }

        public decimal CalculateDeliveryFee(decimal orderAmount, string deliveryType)
        {
            decimal fee = 0;
            
            switch (deliveryType)
            {
                case "Standard":
                    fee = orderAmount < 50 ? 5.00m : 2.50m;
                    break;
                case "Express":
                    fee = 10.00m;
                    break;
                case "Scheduled":
                    fee = 3.00m;
                    break;
                case "Subscription":
                    fee = 0.00m; // Бесплатная доставка для подписок
                    break;
            }

            return fee;
        }
    }
}
