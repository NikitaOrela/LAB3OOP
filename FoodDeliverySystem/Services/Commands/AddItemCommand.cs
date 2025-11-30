using FoodDeliverySystem.Core.Entities;
using FoodDeliverySystem.Core.Interfaces;

namespace FoodDeliverySystem.Services.Commands
{
    public class AddItemCommand : IOrderCommand
    {
        private readonly Order _order;
        private readonly IOrderItem _item;
        private bool _executed = false;

        public AddItemCommand(Order order, IOrderItem item)
        {
            _order = order;
            _item = item;
        }

        public void Execute()
        {
            if (!_executed)
            {
                _order.AddItem(_item);
                _executed = true;
                Console.WriteLine($"Added item: {_item.Name} to order #{_order.OrderId}");
            }
        }

        public void Undo()
        {
            if (_executed)
            {
                _order.RemoveItem(_item.ItemId);
                _executed = false;
                Console.WriteLine($"Removed item: {_item.Name} from order #{_order.OrderId}");
            }
        }

        public string GetCommandDescription()
        {
            return $"Add item: {_item.Name} (Quantity: {_item.Quantity})";
        }
    }
}