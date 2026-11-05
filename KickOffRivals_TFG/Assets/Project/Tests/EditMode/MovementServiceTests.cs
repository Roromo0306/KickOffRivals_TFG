
using System;
using NUnit.Framework;
using KickOffRivals.Application.Services;
using KickOffRivals.Domain.Models;

namespace KickOffRivals.Tests.EditMode
{
    public sealed class MovementServiceTests
    {
        [Test]
        public void MoveRight_ChangesXPosition()
        {
            var service = new MovementService(new FieldBounds(13f, 6f),6f);

            var next = service.CalculateNext(new FieldPosition(0f, 0f),1f,0f,1f);

            Assert.AreEqual(6f, next.X, 0.001f);
            Assert.AreEqual(0f, next.Z, 0.001f);
        }

        [Test]
        public void DiagonalMovement_DoesNotIncreaseSpeed()
        {
            var service = new MovementService(new FieldBounds(13f, 6f),6f);

            var next = service.CalculateNext(new FieldPosition(0f, 0f),1f,1f,1f);

            double distance = Math.Sqrt(next.X * next.X +next.Z * next.Z);

            Assert.AreEqual(6f, distance, 0.001f);
        }

        [Test]
        public void Movement_CannotLeaveFieldBounds()
        {
            var service = new MovementService(new FieldBounds(13f, 6f),6f);

            var next = service.CalculateNext(new FieldPosition(12f, 5f),1f,1f,2f);

            Assert.AreEqual(13f, next.X, 0.001f);
            Assert.AreEqual(6f, next.Z, 0.001f);
        }

        [Test]
        public void ZeroInput_DoesNotMovePlayer()
        {
            var service = new MovementService(new FieldBounds(13f, 6f),6f);

            var next = service.CalculateNext(new FieldPosition(2f, 3f),0f,0f,1f);

            Assert.AreEqual(2f, next.X, 0.001f);
            Assert.AreEqual(3f, next.Z, 0.001f);
        }
    }
}
