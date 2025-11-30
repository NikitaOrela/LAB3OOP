using FoodDeliverySystem.Core.Enums;

namespace FoodDeliverySystem.Management.States
{
    public class CancelledState : OrderState
    {
        public override OrderStatus Status => OrderStatus.Cancelled;

        public override bool CanTransitionTo(OrderState newState)
        {
            return false; // Отмененный заказ не может менять статус
        }

        public override void HandleStateChange(Management.OrderManager manager)
        {
            Console.WriteLine($"Order {manager.OrderId} has been cancelled.");
            // Здесь может быть логика уведомления о отмене
        }

        public override string GetStatusDescription()
        {
            return "Order has been cancelled";
        }
    }
}
