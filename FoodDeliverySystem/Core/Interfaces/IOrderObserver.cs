namespace FoodDeliverySystem.Core.Interfaces
{
    public interface IOrderObserver
    {
        void Update(string orderId, Core.Enums.OrderStatus newStatus);
        string GetObserverType();
    }
}