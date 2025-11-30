using FoodDeliverySystem.Core.Enums;

namespace FoodDeliverySystem.Management.States
{
    public class OutForDeliveryState : OrderState
    {
        public override OrderStatus Status => OrderStatus.OutForDelivery;

        public override bool CanTransitionTo(OrderState newState)
        {
            return newState.Status == OrderStatus.Delivered;
        }

        public override void HandleStateChange(Management.OrderManager manager)
        {
            Console.WriteLine($"Order {manager.OrderId} is out for delivery.");
            // Отслеживание доставки
        }

        public override string GetStatusDescription()
        {
            return "Order is out for delivery";
        }
    }
}