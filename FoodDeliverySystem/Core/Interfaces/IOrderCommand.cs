namespace FoodDeliverySystem.Core.Interfaces
{
    public interface IOrderCommand
    {
        void Execute();
        void Undo();
        string GetCommandDescription();
    }
}