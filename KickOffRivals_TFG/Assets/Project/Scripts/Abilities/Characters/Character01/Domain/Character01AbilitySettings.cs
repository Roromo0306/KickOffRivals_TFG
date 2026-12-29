
using System;

namespace KickOffRivals.Domain.Models
{
    public sealed class Character01AbilitySettings
    {
        public float NormalCooldown { get; }
        public float PassWindow { get; }
        public float PassMultiplier { get; }

        public float ReceiverSpeedMultiplier { get; }
        public float ReceiverBuffDuration { get; }

        public float ZoneRadius { get; }
        public float ZoneDuration { get; }
        public float ZoneSpeedMultiplier { get; }

        public float PassCharge { get; }
        public float TackleCharge { get; }
        public float OrbCharge { get; }

        public Character01AbilitySettings(
            float normalCooldown,
            float passWindow,
            float passMultiplier,
            float receiverSpeedMultiplier,
            float receiverBuffDuration,
            float zoneRadius,
            float zoneDuration,
            float zoneSpeedMultiplier,
            float passCharge,
            float tackleCharge,
            float orbCharge)
        {
            ValidatePositive(normalCooldown);
            ValidatePositive(passWindow);
            ValidatePositive(receiverBuffDuration);
            ValidatePositive(zoneRadius);
            ValidatePositive(zoneDuration);

            if (!IsValidMultiplier(passMultiplier) || !IsValidMultiplier(receiverSpeedMultiplier) || !IsValidMultiplier(zoneSpeedMultiplier))
            {
                throw new ArgumentException("Multiplicadores de habilidad no validos.");
            }

            ValidateCharge(passCharge);
            ValidateCharge(tackleCharge);
            ValidateCharge(orbCharge);

            NormalCooldown = normalCooldown;
            PassWindow = passWindow;
            PassMultiplier = passMultiplier;

            ReceiverSpeedMultiplier =
                receiverSpeedMultiplier;

            ReceiverBuffDuration = receiverBuffDuration;

            ZoneRadius = zoneRadius;
            ZoneDuration = zoneDuration;
            ZoneSpeedMultiplier = zoneSpeedMultiplier;

            PassCharge = passCharge;
            TackleCharge = tackleCharge;
            OrbCharge = orbCharge;
        }

        private static void ValidatePositive(float value)
        {
            if (value <= 0f || float.IsNaN(value) || float.IsInfinity(value))
            {
                throw new ArgumentOutOfRangeException(nameof(value));
            }
        }

        private static bool IsValidMultiplier(float value)
        {
            return value >= 1f && !float.IsNaN(value) && !float.IsInfinity(value);
        }

        private static void ValidateCharge(float value)
        {
            if (value <= 0f || value > 1f || float.IsNaN(value) || float.IsInfinity(value))
            {
                throw new ArgumentOutOfRangeException(nameof(value));
            }
        }
    }
}
