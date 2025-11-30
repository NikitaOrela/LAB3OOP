using FoodDeliverySystem.Core.Entities;
using FoodDeliverySystem.Core.Interfaces;

namespace FoodDeliverySystem.Services.Decorators
{
    public abstract class OrderDecorator : IOrder
    {
        protected readonly IOrder _decoratedOrder;

        protected OrderDecorator(IOrder order)
        {
            _decoratedOrder = order;
        }

        public virtual string OrderId => _decoratedOrder.OrderId;
        public virtual string CustomerName => _decoratedOrder.CustomerName;
        public virtual string DeliveryAddress => _decoratedOrder.DeliveryAddress;
        public virtual Core.Enums.OrderType OrderType => _decoratedOrder.OrderType;
        public virtual Core.Enums.OrderStatus Status => _decoratedOrder.Status;
        public virtual DateTime OrderTime => _decoratedOrder.OrderTime;

        public virtual void AddItem(IOrderItem item)
        {
            _decoratedOrder.AddItem(item);
        }

        public virtual void RemoveItem(string itemId)
        {
            _decoratedOrder.RemoveItem(itemId);
        }

        public virtual decimal CalculateTotal()
        {
            return _decoratedOrder.CalculateTotal();
        }

        public virtual string GetOrderSummary()
        {
            return _decoratedOrder.GetOrderSummary();
        }
    }
}