namespace FoodDeliverySystem.Core.Enums
{
    public enum OrderStatus
    {
        Pending,        // Ожидает подтверждения
        Preparing,      // Готовится
        ReadyForDelivery, // Готов к доставке
        OutForDelivery, // В пути
        Delivered,      // Доставлен
        Cancelled       // Отменен
    }
}