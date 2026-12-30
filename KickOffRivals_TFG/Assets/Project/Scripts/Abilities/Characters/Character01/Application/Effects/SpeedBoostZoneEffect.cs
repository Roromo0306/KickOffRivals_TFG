
using System;
using KickOffRivals.Domain.Models;

namespace KickOffRivals.Application.Services
{
    public sealed class SpeedBoostZoneEffect : IAbilityEffect
    {
        private readonly Character01AbilitySettings _settings;

        private bool _activated;
        private float _expiresAt;

        public FieldPosition Center { get; private set; }

        public float Radius => _settings.ZoneRadius;

        public SpeedBoostZoneEffect(Character01AbilitySettings settings)
        {
            _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        }

        public void Activate(float now, FieldPosition origin)
        {
            // Posesion inicial de la zona al activarse
            Center = origin;

            _expiresAt = now + _settings.ZoneDuration;

            _activated = true;
        }

        public void UpdateCenter(FieldPosition newCenter, float now)
        {
            if (!IsActive(now))
            {
                return;

            }

            Center = newCenter;
        }

        public bool IsActive(float now)
        {
            return _activated && now < _expiresAt;
        }

        public float GetSpeedMultiplier(FieldPosition playerPosition, float now)
        {
            if (!IsActive(now))
            {
                return 1f;
            }

            double dx = playerPosition.X - Center.X;

            double dz = playerPosition.Z - Center.Z;

            double distanceSquared = dx * dx + dz * dz;

            double radiusSquared = (double)Radius * Radius;

            return distanceSquared <= radiusSquared ? _settings.ZoneSpeedMultiplier : 1f;
        }
    }
}
