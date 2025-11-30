using Microsoft.VisualStudio.TestTools.UnitTesting;
using FoodDeliverySystem.Core.Builders;
using FoodDeliverySystem.Core.Entities;
using FoodDeliverySystem.Core.Enums;
using FoodDeliverySystem.Services.Commands;

namespace FoodDeliverySystem.Tests.Services.Commands
{
    [TestClass]
    public class CommandTests
    {
        [TestMethod]
        public void AddItemCommand_ShouldAddItemToOrder()
        {
            // Arrange
            var order = new OrderBuilder()
                .SetCustomer("Test", "Address")
                .Build();
                
            var item = new MenuItem("ITEM1", "Pizza", 12.99m, "Main", "Delicious", 15);
            var command = new AddItemCommand(order, item);

            // Act
            command.Execute();

            // Assert
            Assert.AreEqual(1, order.GetItemCount());
        }

        [TestMethod]
        public void AddItemCommand_ShouldBeUndoable()
        {
            // Arrange
            var order = new OrderBuilder()
                .SetCustomer("Test", "Address")
                .Build();
                
            var item = new MenuItem("ITEM1", "Pizza", 12.99m, "Main", "Delicious", 15);
            var command = new AddItemCommand(order, item);

            // Act
            command.Execute();
            command.Undo();

            // Assert
            Assert.AreEqual(0, order.GetItemCount());
        }

        [TestMethod]
        public void UpdateStatusCommand_ShouldChangeOrderStatus()
        {
            // Arrange
            var order = new OrderBuilder()
                .SetCustomer("Test", "Address")
                .Build();
                
            var command = new UpdateStatusCommand(order, OrderStatus.Preparing);

            // Act
            command.Execute();

            // Assert
            Assert.AreEqual(OrderStatus.Preparing, order.Status);
        }

        [TestMethod]
        public void UpdateStatusCommand_ShouldBeUndoable()
        {
            // Arrange
            var order = new OrderBuilder()
                .SetCustomer("Test", "Address")
                .Build();
                
            var originalStatus = order.Status;
            var command = new UpdateStatusCommand(order, OrderStatus.Preparing);

            // Act
            command.Execute();
            command.Undo();

            // Assert
            Assert.AreEqual(originalStatus, order.Status);
        }

        [TestMethod]
        public void CommandInvoker_ShouldExecuteAndUndoCommands()
        {
            // Arrange
            var order = new OrderBuilder()
                .SetCustomer("Test", "Address")
                .Build();
                
            var item = new MenuItem("ITEM1", "Pizza", 12.99m, "Main", "Delicious", 15);
            var command = new AddItemCommand(order, item);
            var invoker = new CommandInvoker();

            // Act
            invoker.ExecuteCommand(command);
            invoker.Undo();

            // Assert
            Assert.AreEqual(0, order.GetItemCount());
        }
    }
}