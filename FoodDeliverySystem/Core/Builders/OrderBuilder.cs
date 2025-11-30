using FoodDeliverySystem.Core.Entities;
using FoodDeliverySystem.Core.Enums;
using FoodDeliverySystem.Core.Interfaces;

namespace FoodDeliverySystem.Core.Builders
{
    public class OrderBuilder
    {
        private string? _orderId;
        private string? _customerName;
        private string? _deliveryAddress;
        private OrderType _orderType = OrderType.Standard;
        private PaymentMethod _paymentMethod = PaymentMethod.Cash;
        private string _specialInstructions = string.Empty;
        private readonly List<IOrderItem> _items;

        public OrderBuilder()
        {
            _items = new List<IOrderItem>();
            _orderId = GenerateOrderId();
        }

        public OrderBuilder SetCustomer(string name, string address)
        {
            _customerName = name ?? throw new ArgumentNullException(nameof(name));
            _deliveryAddress = address ?? throw new ArgumentNullException(nameof(address));
            return this;
        }

        public OrderBuilder SetOrderType(OrderType orderType)
        {
            _orderType = orderType;
            return this;
        }

        public OrderBuilder SetPaymentMethod(PaymentMethod paymentMethod)
        {
            _paymentMethod = paymentMethod;
            return this;
        }

        public OrderBuilder AddItem(IOrderItem item)
        {
            _items.Add(item ?? throw new ArgumentNullException(nameof(item)));
            return this;
        }

        public OrderBuilder SetSpecialInstructions(string instructions)
        {
            _specialInstructions = instructions ?? string.Empty;
            return this;
        }

        public OrderBuilder WithCustomId(string customId)
        {
            _orderId = customId ?? throw new ArgumentNullException(nameof(customId));
            return this;
        }

        public Order Build()
        {
            if (string.IsNullOrEmpty(_customerName) || string.IsNullOrEmpty(_deliveryAddress))
            {
                throw new InvalidOperationException("Customer name and delivery address are required");
            }

            var order = new Order(_orderId!, _customerName, _deliveryAddress, _orderType, _paymentMethod);
            
            foreach (var item in _items)
            {
                order.AddItem(item);
            }

            if (!string.IsNullOrEmpty(_specialInstructions))
            {
                order.SetSpecialInstructions(_specialInstructions);
            }

            return order;
        }

        private string GenerateOrderId()
        {
            return $"ORD_{DateTime.Now:yyyyMMddHHmmss}_{new Random().Next(1000, 9999)}";
        }
    }
}
