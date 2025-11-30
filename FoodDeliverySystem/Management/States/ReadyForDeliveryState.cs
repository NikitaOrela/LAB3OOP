using FoodDeliverySystem.Core.Enums;

namespace FoodDeliverySystem.Management.States
{
    public class ReadyForDeliveryState : OrderState
    {
        public override OrderStatus Status => OrderStatus.ReadyForDelivery;

        public override bool CanTransitionTo(OrderState newState)
        {
            return newState.Status == OrderStatus.OutForDelivery;
        }

        public override void HandleStateChange(Management.OrderManager manager)
        {
            Console.WriteLine($"Order {manager.OrderId} is ready for delivery.");
            // Уведомление курьеров
        }

        public override string GetStatusDescription()
        {
            return "Order is ready for delivery";
        }
    }
}