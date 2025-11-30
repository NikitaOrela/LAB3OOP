using Microsoft.VisualStudio.TestTools.UnitTesting;
using FoodDeliverySystem.Management.States;
using FoodDeliverySystem.Core.Enums;

namespace FoodDeliverySystem.Tests.Management.States
{
    [TestClass]
    public class OrderStateTests
    {
        [TestMethod]
        public void PendingState_ShouldAllowTransitionToPreparingOrCancelled()
        {
            // Arrange
            var pendingState = new PendingState();

            // Act & Assert
            Assert.IsTrue(pendingState.CanTransitionTo(new PreparingState()));
            Assert.IsTrue(pendingState.CanTransitionTo(new CancelledState()));
            Assert.IsFalse(pendingState.CanTransitionTo(new ReadyForDeliveryState()));
        }

        [TestMethod]
        public void PreparingState_ShouldAllowTransitionToReadyOrCancelled()
        {
            // Arrange
            var preparingState = new PreparingState();

            // Act & Assert
            Assert.IsTrue(preparingState.CanTransitionTo(new ReadyForDeliveryState()));
            Assert.IsTrue(preparingState.CanTransitionTo(new CancelledState()));
            Assert.IsFalse(preparingState.CanTransitionTo(new PendingState()));
        }

        [TestMethod]
        public void ReadyForDeliveryState_ShouldAllowTransitionToOutForDeliveryOnly()
        {
            // Arrange
            var readyState = new ReadyForDeliveryState();

            // Act & Assert
            Assert.IsTrue(readyState.CanTransitionTo(new OutForDeliveryState()));
            Assert.IsFalse(readyState.CanTransitionTo(new PreparingState()));
            Assert.IsFalse(readyState.CanTransitionTo(new PendingState()));
        }

        [TestMethod]
        public void OutForDeliveryState_ShouldAllowTransitionToDeliveredOnly()
        {
            // Arrange
            var outForDeliveryState = new OutForDeliveryState();

            // Act & Assert
            Assert.IsTrue(outForDeliveryState.CanTransitionTo(new DeliveredState()));
            Assert.IsFalse(outForDeliveryState.CanTransitionTo(new ReadyForDeliveryState()));
        }

        [TestMethod]
        public void DeliveredState_ShouldNotAllowAnyTransitions()
        {
            // Arrange
            var deliveredState = new DeliveredState();

            // Act & Assert
            Assert.IsFalse(deliveredState.CanTransitionTo(new PendingState()));
            Assert.IsFalse(deliveredState.CanTransitionTo(new PreparingState()));
            Assert.IsFalse(deliveredState.CanTransitionTo(new ReadyForDeliveryState()));
        }

        [TestMethod]
        public void CancelledState_ShouldNotAllowAnyTransitions()
        {
            // Arrange
            var cancelledState = new CancelledState();

            // Act & Assert
            Assert.IsFalse(cancelledState.CanTransitionTo(new PendingState()));
            Assert.IsFalse(cancelledState.CanTransitionTo(new PreparingState()));
            Assert.IsFalse(cancelledState.CanTransitionTo(new ReadyForDeliveryState()));
        }
    }
}
