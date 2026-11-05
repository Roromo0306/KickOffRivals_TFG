using System;
using KickOffRivals.Domain.Models;

namespace KickOffRivals.Application.Services
{
    public sealed class MovementService
    {
        private readonly FieldBounds _bounds;
        private readonly float _speed;

        public MovementService(FieldBounds bounds, float speed)
        {
            _bounds = bounds ?? throw new ArgumentNullException(nameof(bounds));

            if(float.IsNaN(speed) || float.IsInfinity(speed) || speed <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(speed));
            }

            _speed = speed;
        }

        public FieldPosition CalculateNext(FieldPosition current, float horizontal, float vertical, float deltaTime)
        {
            if (float.IsNaN(horizontal) || float.IsInfinity(horizontal) || float.IsNaN(vertical) || float.IsInfinity(vertical) || float.IsNaN(deltaTime) || float.IsInfinity(deltaTime) || deltaTime < 0f)
            {
                throw new ArgumentException("Los valores de movimiento deben ser válidos");
            }

            double magnitudeSquared = (double)horizontal * horizontal + (double)vertical * vertical;

            if(magnitudeSquared > 1.0)
            {
                double normalization = 1.0 / Math.Sqrt(magnitudeSquared);

                horizontal *= (float)normalization;
                vertical *= (float)normalization;
            }

            float nextX = current.X + horizontal * _speed * deltaTime;
            float nextZ = current.Z + vertical * _speed * deltaTime;

            return _bounds.Clamp(new FieldPosition(nextX, nextZ));
        }

    }
}