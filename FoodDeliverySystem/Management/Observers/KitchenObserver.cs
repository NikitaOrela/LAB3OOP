using FoodDeliverySystem.Core.Enums;
using FoodDeliverySystem.Core.Interfaces;

namespace FoodDeliverySystem.Management.Observers
{
    public class KitchenObserver : IOrderObserver
    {
        private string _kitchenId;

        public KitchenObserver(string kitchenId)
        {
            _kitchenId = kitchenId;
        }

        public void Update(string orderId, OrderStatus newStatus)
        {
            if (newStatus == OrderStatus.Preparing)
            {
                Console.WriteLine($"Kitchen {_kitchenId}: Starting preparation for order #{orderId}");
                PrepareOrder(orderId);
            }
            else if (newStatus == OrderStatus.ReadyForDelivery)
            {
                Console.WriteLine($"Kitchen {_kitchenId}: Order #{orderId} is ready for pickup");
            }
        }

        public string GetObserverType()
        {
            return "Kitchen";
        }

        private void PrepareOrder(string orderId)
        {
            // Симуляция процесса приготовления
            Console.WriteLine($"[KITCHEN {_kitchenId}] Preparing order #{orderId}...");
            Thread.Sleep(1000); // Имитация времени приготовления
            Console.WriteLine($"[KITCHEN {_kitchenId}] Order #{orderId} preparation completed");
        }
    }
}