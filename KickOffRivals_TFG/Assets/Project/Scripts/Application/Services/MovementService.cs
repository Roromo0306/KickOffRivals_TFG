using System;
using KickOffRivals.Domain.Models;

namespace KickOffRivals.Application.Services
{
    public sealed class MovementService
    {
        private readonly FieldBounds _bounds;
        private readonly float _speed;
        private float _speedMultiplier = 1f;

        public MovementService(FieldBounds bounds, float speed)
        {
            _bounds = bounds ?? throw new ArgumentNullException(nameof(bounds));

            if (!IsPositiveFinite(speed))
            {
                throw new ArgumentOutOfRangeException(nameof(speed));
            }

            _speed = speed;
        }

        public void SetSpeedMultiplier(float multiplier)
        {
            if (!IsPositiveFinite(multiplier))
            {
                throw new ArgumentOutOfRangeException(nameof(multiplier));
            }
            _speedMultiplier = multiplier;
        }

        public FieldPosition CalculateNext(FieldPosition current, float horizontal, float vertical, float deltaTime, float personalSpeedMultiplier = 1f)
        {
            if (float.IsNaN(horizontal) || float.IsInfinity(horizontal) || float.IsNaN(vertical) || float.IsInfinity(vertical) || float.IsNaN(deltaTime) || float.IsInfinity(deltaTime) || deltaTime < 0f)
            {
                throw new ArgumentException("Los valores de movimiento deben ser válidos");
            }

            double lengthSquared = (double)horizontal * horizontal + (double)vertical * vertical;

            if(lengthSquared > 1.0)
            {
               float factor = (float)(1.0/Math.Sqrt(lengthSquared));

                horizontal *= factor;
                vertical *= factor;
            }
            float speed = _speed * _speedMultiplier * personalSpeedMultiplier;     

            return _bounds.Clamp(new FieldPosition(current.X + horizontal * speed * deltaTime, current.Z + vertical * speed * deltaTime));
        }

        private static bool IsPositiveFinite(float value)
        {
            return value > 0f && !float.IsNaN(value) && !float.IsInfinity(value);
        }

    }
}