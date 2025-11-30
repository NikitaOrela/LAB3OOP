using FoodDeliverySystem.Core.Interfaces;

namespace FoodDeliverySystem.Core.Entities
{
    public class MenuItem : IOrderItem
    {
        public string ItemId { get; private set; }
        public string Name { get; private set; }
        public decimal BasePrice { get; private set; }
        public int Quantity { get; private set; }
        public string Category { get; private set; }
        public string Description { get; private set; }
        public int PreparationTime { get; private set; } // в минутах

        public MenuItem(string itemId, string name, decimal price, string category, string description, int prepTime)
        {
            ItemId = itemId;
            Name = name;
            BasePrice = price;
            Category = category;
            Description = description;
            PreparationTime = prepTime;
            Quantity = 1;
        }

        public void SetQuantity(int quantity)
        {
            Quantity = quantity > 0 ? quantity : 1;
        }

        public decimal CalculatePrice()
        {
            return BasePrice * Quantity;
        }

        public string GetDescription()
        {
            return $"{Name} ({Category}) - {BasePrice:C} x {Quantity} = {CalculatePrice():C}";
        }
    }
}