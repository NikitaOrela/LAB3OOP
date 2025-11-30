using FoodDeliverySystem.Core.Enums;

namespace FoodDeliverySystem.Management.States
{
    public class DeliveredState : OrderState
    {
        public override OrderStatus Status => OrderStatus.Delivered;

        public override bool CanTransitionTo(OrderState newState)
        {
            return false; // Доставленный заказ не может изменить статус
        }

        public override void HandleStateChange(Management.OrderManager manager)
        {
            Console.WriteLine($"Order {manager.OrderId} has been delivered successfully!");
            // Уведомление о успешной доставке
        }

        public override string GetStatusDescription()
        {
            return "Order has been delivered";
        }
    }
}