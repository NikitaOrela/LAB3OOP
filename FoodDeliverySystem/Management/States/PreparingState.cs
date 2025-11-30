using FoodDeliverySystem.Core.Enums;

namespace FoodDeliverySystem.Management.States
{
    public class PreparingState : OrderState
    {
        public override OrderStatus Status => OrderStatus.Preparing;

        public override bool CanTransitionTo(OrderState newState)
        {
            return newState.Status == OrderStatus.ReadyForDelivery || 
                   newState.Status == OrderStatus.Cancelled;
        }

        public override void HandleStateChange(Management.OrderManager manager)
        {
            Console.WriteLine($"Order {manager.OrderId} is now being prepared.");
            // Здесь может быть логика уведомления кухни
        }

        public override string GetStatusDescription()
        {
            return "Order is being prepared";
        }
    }
}