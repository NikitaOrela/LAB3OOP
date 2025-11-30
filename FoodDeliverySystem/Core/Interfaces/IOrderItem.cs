namespace FoodDeliverySystem.Core.Interfaces
{
    public interface IOrderItem
    {
        string ItemId { get; }
        string Name { get; }
        decimal BasePrice { get; }
        int Quantity { get; }
        string Category { get; }
        
        decimal CalculatePrice();
        string GetDescription();
    }
}