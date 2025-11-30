using FoodDeliverySystem.Core.Enums;

namespace FoodDeliverySystem.Core.Interfaces
{
    public interface IOrder
    {
        string OrderId { get; }
        string CustomerName { get; }
        string DeliveryAddress { get; }
        OrderType OrderType { get; }
        OrderStatus Status { get; }
        DateTime OrderTime { get; }
        
        void AddItem(IOrderItem item);
        void RemoveItem(string itemId);
        decimal CalculateTotal();
        string GetOrderSummary();
    }
}