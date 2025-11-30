using FoodDeliverySystem.Core.Enums;
using FoodDeliverySystem.Core.Interfaces;

namespace FoodDeliverySystem.Management.Observers
{
    public class DeliveryObserver : IOrderObserver
    {
        private string _deliveryPersonId;

        public DeliveryObserver(string deliveryPersonId)
        {
            _deliveryPersonId = deliveryPersonId;
        }

        public void Update(string orderId, OrderStatus newStatus)
        {
            if (newStatus == OrderStatus.ReadyForDelivery)
            {
                Console.WriteLine($"Delivery person {_deliveryPersonId}: Order #{orderId} is ready for delivery");
                AssignDelivery(orderId);
            }
            else if (newStatus == OrderStatus.OutForDelivery)
            {
                Console.WriteLine($"Delivery person {_deliveryPersonId}: Order #{orderId} is now out for delivery");
                StartDelivery(orderId);
            }
        }

        public string GetObserverType()
        {
            return "Delivery";
        }

        private void AssignDelivery(string orderId)
        {
            Console.WriteLine($"[DELIVERY] Order #{orderId} assigned to {_deliveryPersonId}");
        }

        private void StartDelivery(string orderId)
        {
            Console.WriteLine($"[DELIVERY] {_deliveryPersonId} starting delivery for order #{orderId}");
            // Симуляция процесса доставки
            Thread.Sleep(2000);
            Console.WriteLine($"[DELIVERY] {_deliveryPersonId} completed delivery for order #{orderId}");
        }
    }
}