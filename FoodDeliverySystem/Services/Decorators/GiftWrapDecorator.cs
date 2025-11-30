using FoodDeliverySystem.Core.Entities;
using FoodDeliverySystem.Core.Interfaces;

namespace FoodDeliverySystem.Services.Decorators
{
    public class GiftWrapDecorator : OrderDecorator
    {
        private readonly decimal _giftWrapFee;

        public GiftWrapDecorator(IOrder order, decimal giftWrapFee = 3.00m) : base(order)
        {
            _giftWrapFee = giftWrapFee;
        }

        public override decimal CalculateTotal()
        {
            return base.CalculateTotal() + _giftWrapFee;
        }

        public override string GetOrderSummary()
        {
            var summary = base.GetOrderSummary();
            summary = summary.Replace("Subtotal:", $"Gift Wrap Fee: {_giftWrapFee:C}\nSubtotal:");
            return summary + $"\nTotal with Gift Wrap: {CalculateTotal():C}";
        }
    }
}