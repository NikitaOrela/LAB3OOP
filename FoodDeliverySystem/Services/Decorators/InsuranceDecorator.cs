using FoodDeliverySystem.Core.Entities;
using FoodDeliverySystem.Core.Interfaces;

namespace FoodDeliverySystem.Services.Decorators
{
    public class InsuranceDecorator : OrderDecorator
    {
        private readonly decimal _insuranceFee;
        private readonly decimal _insurancePercentage;

        public InsuranceDecorator(IOrder order, decimal insurancePercentage = 0.05m) : base(order)
        {
            _insurancePercentage = insurancePercentage;
            _insuranceFee = base.CalculateTotal() * _insurancePercentage;
        }

        public override decimal CalculateTotal()
        {
            return base.CalculateTotal() + _insuranceFee;
        }

        public override string GetOrderSummary()
        {
            var summary = base.GetOrderSummary();
            summary = summary.Replace("Subtotal:", $"Delivery Insurance: {_insuranceFee:C} ({_insurancePercentage:P0})\nSubtotal:");
            return summary + $"\nTotal with Insurance: {CalculateTotal():C}";
        }
    }
}