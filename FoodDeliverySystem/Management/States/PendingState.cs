using FoodDeliverySystem.Core.Enums;

namespace FoodDeliverySystem.Management.States
{
    public class PendingState : OrderState
    {
        public override OrderStatus Status => OrderStatus.Pending;

        public override bool CanTransitionTo(OrderState newState)
        {
            return newState.Status == OrderStatus.Preparing || 
                   newState.Status == OrderStatus.Cancelled;
        }

        public override void HandleStateChange(Management.OrderManager manager)
        {
            Console.WriteLine($"Order {manager.OrderId} is now pending confirmation.");
        }

        public override string GetStatusDescription()
        {
            return "Order is pending confirmation";
        }
    }
}