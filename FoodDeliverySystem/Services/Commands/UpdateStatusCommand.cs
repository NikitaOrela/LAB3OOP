using FoodDeliverySystem.Core.Entities;
using FoodDeliverySystem.Core.Enums;
using FoodDeliverySystem.Core.Interfaces;

namespace FoodDeliverySystem.Services.Commands
{
    public class UpdateStatusCommand : IOrderCommand
    {
        private readonly Order _order;
        private readonly OrderStatus _newStatus;
        private OrderStatus _previousStatus;
        private bool _executed = false;

        public UpdateStatusCommand(Order order, OrderStatus newStatus)
        {
            _order = order;
            _newStatus = newStatus;
        }

        public void Execute()
        {
            if (!_executed)
            {
                _previousStatus = _order.Status;
                _order.UpdateStatus(_newStatus);
                _executed = true;
                Console.WriteLine($"Updated order #{_order.OrderId} status from {_previousStatus} to {_newStatus}");
            }
        }

        public void Undo()
        {
            if (_executed)
            {
                _order.UpdateStatus(_previousStatus);
                _executed = false;
                Console.WriteLine($"Reverted order #{_order.OrderId} status from {_newStatus} to {_previousStatus}");
            }
        }

        public string GetCommandDescription()
        {
            return $"Update status to: {_newStatus}";
        }
    }
}