using FoodDeliverySystem.Core.Enums;

namespace FoodDeliverySystem.Management.States
{
    public abstract class OrderState
    {
        public abstract OrderStatus Status { get; }
        public abstract bool CanTransitionTo(OrderState newState);
        public abstract void HandleStateChange(OrderManager manager);
        public abstract string GetStatusDescription();
    }
}
