using FoodDeliverySystem.Core.Enums;
using FoodDeliverySystem.Core.Interfaces;
using System.Collections.Generic;
using System.Linq;

namespace FoodDeliverySystem.Core.Entities
{
    public class Order : IOrder
    {
        public string OrderId { get; private set; }
        public string CustomerName { get; private set; }
        public string DeliveryAddress { get; private set; }
        public OrderType OrderType { get; private set; }
        public OrderStatus Status { get; private set; }
        public DateTime OrderTime { get; private set; }
        public PaymentMethod PaymentMethod { get; private set; }
        public string SpecialInstructions { get; private set; }

        private readonly List<IOrderItem> _items;

        public Order(string orderId, string customerName, string deliveryAddress, OrderType orderType, PaymentMethod paymentMethod)
        {
            OrderId = orderId;
            CustomerName = customerName;
            DeliveryAddress = deliveryAddress;
            OrderType = orderType;
            PaymentMethod = paymentMethod;
            Status = OrderStatus.Pending;
            OrderTime = DateTime.Now;
            _items = new List<IOrderItem>();
            SpecialInstructions = string.Empty;
        }

        public void AddItem(IOrderItem item)
        {
            var existingItem = _items.FirstOrDefault(i => i.ItemId == item.ItemId);
            if (existingItem != null)
            {
                // Для упрощения, если предмет уже есть, увеличиваем количество
                if (existingItem is MenuItem menuItem)
                {
                    menuItem.SetQuantity(menuItem.Quantity + item.Quantity);
                }
            }
            else
            {
                _items.Add(item);
            }
        }

        public void RemoveItem(string itemId)
        {
            var item = _items.FirstOrDefault(i => i.ItemId == itemId);
            if (item != null)
            {
                _items.Remove(item);
            }
        }

        public void UpdateStatus(OrderStatus newStatus)
        {
            Status = newStatus;
        }

        public void SetSpecialInstructions(string instructions)
        {
            SpecialInstructions = instructions;
        }

        public decimal CalculateTotal()
        {
            return _items.Sum(item => item.CalculatePrice());
        }

        public int GetTotalPreparationTime()
        {
            return _items.OfType<MenuItem>().Sum(item => ((MenuItem)item).PreparationTime);
        }

        public string GetOrderSummary()
        {
            var summary = $"Order #{OrderId}\n";
            summary += $"Customer: {CustomerName}\n";
            summary += $"Address: {DeliveryAddress}\n";
            summary += $"Type: {OrderType}\n";
            summary += $"Status: {Status}\n";
            summary += $"Order Time: {OrderTime:yyyy-MM-dd HH:mm}\n";
            summary += $"Payment: {PaymentMethod}\n";
            
            if (!string.IsNullOrEmpty(SpecialInstructions))
            {
                summary += $"Special Instructions: {SpecialInstructions}\n";
            }

            summary += "\nItems:\n";
            foreach (var item in _items)
            {
                summary += $"  - {item.GetDescription()}\n";
            }

            summary += $"\nSubtotal: {CalculateTotal():C}";
            summary += $"\nEstimated Preparation Time: {GetTotalPreparationTime()} minutes";

            return summary;
        }

        public IEnumerable<IOrderItem> GetItems()
        {
            return _items.AsReadOnly();
        }

        public int GetItemCount()
        {
            return _items.Count;
        }
    }
}