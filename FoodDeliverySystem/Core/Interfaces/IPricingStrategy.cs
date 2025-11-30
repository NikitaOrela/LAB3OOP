namespace FoodDeliverySystem.Core.Interfaces
{
    public interface IPricingStrategy
    {
        decimal CalculateFinalPrice(decimal basePrice, int itemCount, string customerType);
        decimal ApplyDiscounts(decimal subtotal, int loyaltyPoints);
        decimal CalculateDeliveryFee(decimal orderAmount, string deliveryType);
    }
}