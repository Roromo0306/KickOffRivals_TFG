using System;

namespace KickOffRivals.Domain.Models
{
    public sealed class TackleRules
    {
        public float Range { get; }
        public float HalfAngleDegrees { get; }
        public float CooldownSeconds { get; }
        public float DashDistance { get; }
        public float DashDuration { get; }

        public double MinimumFacingDot => Math.Cos(HalfAngleDegrees * Math.PI / 180.0);

        public TackleRules(float range,float halfAngleDegrees,float cooldownSeconds,float dashDistance,float dashDuration)
        {
            if (!IsPositiveFinite(range) || !IsPositiveFinite(cooldownSeconds) || !IsPositiveFinite(dashDistance) || !IsPositiveFinite(dashDuration) || float.IsNaN(halfAngleDegrees) || float.IsInfinity(halfAngleDegrees) ||
                halfAngleDegrees <= 0f ||
                halfAngleDegrees >= 90f)
            {
                throw new ArgumentException("Configuracion de tackle no valida.");
            }

            Range = range;
            HalfAngleDegrees = halfAngleDegrees;
            CooldownSeconds = cooldownSeconds;
            DashDistance = dashDistance;
            DashDuration = dashDuration;
        }

        private static bool IsPositiveFinite(float value)
        {
            return value > 0f && !float.IsNaN(value) && !float.IsInfinity(value);
        }

    }
}