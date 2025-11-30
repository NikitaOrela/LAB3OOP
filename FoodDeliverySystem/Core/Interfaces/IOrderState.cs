namespace FoodDeliverySystem.Core.Interfaces
{
    public interface IOrderState
    {
        bool CanTransitionTo(Management.States.OrderState newState);
        void HandleStateChange(Management.OrderManager manager);
        string GetStatusDescription();
    }
}