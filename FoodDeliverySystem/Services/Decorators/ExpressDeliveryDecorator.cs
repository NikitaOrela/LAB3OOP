using FoodDeliverySystem.Core.Entities;
using FoodDeliverySystem.Core.Interfaces;

namespace FoodDeliverySystem.Services.Decorators
{
    public class ExpressDeliveryDecorator : OrderDecorator
    {
        private readonly decimal _expressFee;

        public ExpressDeliveryDecorator(IOrder order, decimal expressFee = 7.50m) : base(order)
        {
            _expressFee = expressFee;
        }

        public override decimal CalculateTotal()
        {
            return base.CalculateTotal() + _expressFee;
        }

        public override string GetOrderSummary()
        {
            var summary = base.GetOrderSummary();
            summary = summary.Replace("Subtotal:", $"Express Delivery Fee: {_expressFee:C}\nSubtotal:");
            return summary + $"\nTotal with Express Delivery: {CalculateTotal():C}";
        }
    }
}