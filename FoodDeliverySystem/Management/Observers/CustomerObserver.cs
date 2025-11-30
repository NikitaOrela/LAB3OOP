using FoodDeliverySystem.Core.Enums;
using FoodDeliverySystem.Core.Interfaces;

namespace FoodDeliverySystem.Management.Observers
{
    public class CustomerObserver : IOrderObserver
    {
        private string _customerName;
        private string _contactInfo;

        public CustomerObserver(string customerName, string contactInfo)
        {
            _customerName = customerName;
            _contactInfo = contactInfo;
        }

        public void Update(string orderId, OrderStatus newStatus)
        {
            string message = GetStatusMessage(newStatus);
            Console.WriteLine($"Notification to {_customerName} ({_contactInfo}): Order #{orderId} - {message}");
            
            // В реальной системе здесь была бы отправка SMS/email/push-уведомления
            SendNotification(message);
        }

        public string GetObserverType()
        {
            return "Customer";
        }

        private string GetStatusMessage(OrderStatus status)
        {
            return status switch
            {
                OrderStatus.Preparing => "Your order is being prepared",
                OrderStatus.ReadyForDelivery => "Your order is ready for delivery",
                OrderStatus.OutForDelivery => "Your order is out for delivery",
                OrderStatus.Delivered => "Your order has been delivered! Enjoy your meal!",
                OrderStatus.Cancelled => "Your order has been cancelled",
                _ => $"Order status updated to: {status}"
            };
        }

        private void SendNotification(string message)
        {
            // Симуляция отправки уведомления
            Console.WriteLine($"[NOTIFICATION SENT] To: {_contactInfo}, Message: {message}");
        }
    }
}