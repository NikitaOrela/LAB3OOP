using FoodDeliverySystem.Core.Interfaces;
using System.Collections.Generic;

namespace FoodDeliverySystem.Services.Commands
{
    public class CommandInvoker
    {
        private readonly Stack<IOrderCommand> _executedCommands = new Stack<IOrderCommand>();
        private readonly Stack<IOrderCommand> _undoneCommands = new Stack<IOrderCommand>();

        public void ExecuteCommand(IOrderCommand command)
        {
            command.Execute();
            _executedCommands.Push(command);
            _undoneCommands.Clear(); // Очищаем стек отмененных команд при новом действии
        }

        public void Undo()
        {
            if (_executedCommands.Count > 0)
            {
                var command = _executedCommands.Pop();
                command.Undo();
                _undoneCommands.Push(command);
            }
        }

        public void Redo()
        {
            if (_undoneCommands.Count > 0)
            {
                var command = _undoneCommands.Pop();
                command.Execute();
                _executedCommands.Push(command);
            }
        }

        public void ShowCommandHistory()
        {
            Console.WriteLine("Command History:");
            foreach (var command in _executedCommands)
            {
                Console.WriteLine($"  - {command.GetCommandDescription()}");
            }
        }
    }
}