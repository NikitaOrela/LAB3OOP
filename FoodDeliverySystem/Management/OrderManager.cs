using FoodDeliverySystem.Core.Entities;
using FoodDeliverySystem.Core.Enums;
using FoodDeliverySystem.Core.Interfaces;
using FoodDeliverySystem.Management.Observers;
using FoodDeliverySystem.Management.States;
using System.Collections.Generic;

namespace FoodDeliverySystem.Management
{
    public class OrderManager
    {
        private readonly Order _order;
        private OrderState _currentState;
        private readonly List<IOrderObserver> _observers;
        private readonly IPricingStrategy _pricingStrategy;

        public string OrderId => _order.OrderId;

        public OrderManager(Order order, IPricingStrategy pricingStrategy)
        {
            _order = order;
            _pricingStrategy = pricingStrategy;
            _observers = new List<IOrderObserver>();
            _currentState = new PendingState();
        }

        public void AddObserver(IOrderObserver observer)
        {
            _observers.Add(observer);
            Console.WriteLine($"Added {observer.GetObserverType()} observer to order #{_order.OrderId}");
        }

        public void RemoveObserver(IOrderObserver observer)
        {
            _observers.Remove(observer);
        }

        public bool TransitionToState(OrderState newState)
        {
            if (_currentState.CanTransitionTo(newState))
            {
                var oldStatus = _currentState.Status;
                _currentState = newState;
                _order.UpdateStatus(newState.Status);

                // Уведомляем наблюдателей
                NotifyObservers(oldStatus, newState.Status);

                newState.HandleStateChange(this);
                return true;
            }

            Console.WriteLine($"Cannot transition from {_currentState.Status} to {newState.Status}");
            return false;
        }

        public void ProcessOrder()
        {
            // Автоматический процесс обработки заказа
            if (TransitionToState(new PreparingState()))
            {
                // Имитация времени приготовления
                Thread.Sleep(1000);
                
                if (TransitionToState(new ReadyForDeliveryState()))
                {
                    Thread.Sleep(500);
                    
                    if (TransitionToState(new OutForDeliveryState()))
                    {
                        Thread.Sleep(2000);
                        TransitionToState(new DeliveredState());
                    }
                }
            }
        }

        public decimal CalculateFinalPrice(string customerType, int loyaltyPoints)
        {
            decimal subtotal = _order.CalculateTotal();
            decimal discountedSubtotal = _pricingStrategy.ApplyDiscounts(subtotal, loyaltyPoints);
            decimal deliveryFee = _pricingStrategy.CalculateDeliveryFee(discountedSubtotal, _order.OrderType.ToString());
            
            return discountedSubtotal + deliveryFee;
        }

        public string GetOrderDetails()
        {
            var details = _order.GetOrderSummary();
            details += $"\nCurrent State: {_currentState.GetStatusDescription()}";
            details += $"\nObservers: {_observers.Count}";
            
            return details;
        }

        private void NotifyObservers(OrderStatus oldStatus, OrderStatus newStatus)
        {
            foreach (var observer in _observers)
            {
                observer.Update(_order.OrderId, newStatus);
            }
        }

        public void CancelOrder()
        {
            if (_currentState.Status != OrderStatus.Delivered && _currentState.Status != OrderStatus.Cancelled)
            {
                if (TransitionToState(new CancelledState()))
                {
                    Console.WriteLine($"Order #{_order.OrderId} has been cancelled successfully");
                }
                else
                {
                    Console.WriteLine($"Cannot cancel order #{_order.OrderId} in current state: {_currentState.Status}");
                }
            }
            else
            {
                Console.WriteLine($"Cannot cancel order #{_order.OrderId} in current state: {_currentState.Status}");
            }
        }
    }
}
