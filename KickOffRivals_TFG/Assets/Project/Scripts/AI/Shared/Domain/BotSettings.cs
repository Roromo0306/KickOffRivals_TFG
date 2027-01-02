using System;

namespace KickOffRivals.AI.Domain
{
    public sealed class BotSettings
    {
        public float DecisionInterval { get; }
        public float StopDistance { get; }
        public float ShootingRange { get; }
        public float PressureRange { get; }
        public float PassingRange { get; }
        public float TackleRange { get; }
        public float TackleCooldown { get; }
        public float SupportLead { get; }
        public float SupportLateral { get; }
        public float DefenseAdvance { get; }
        public float TurningSpeed { get; }
        public float ActionInterval { get; }

        public BotSettings(
            float decisionInterval,
            float stopDistance,
            float shootingRange,
            float pressureRange,
            float passingRange,
            float tackleRange,
            float tackleCooldown,
            float supportLead,
            float supportLateral,
            float defenseAdvance,
            float turningSpeed,
            float actionInterval)
        {
            Validate(decisionInterval);
            Validate(stopDistance);
            Validate(shootingRange);
            Validate(pressureRange);
            Validate(passingRange);
            Validate(tackleRange);
            Validate(tackleCooldown);
            Validate(supportLead);
            Validate(supportLateral);
            Validate(defenseAdvance);
            Validate(turningSpeed);
            Validate(actionInterval);

            DecisionInterval = decisionInterval;
            StopDistance = stopDistance;
            ShootingRange = shootingRange;
            PressureRange = pressureRange;
            PassingRange = passingRange;
            TackleRange = tackleRange;
            TackleCooldown = tackleCooldown;
            SupportLead = supportLead;
            SupportLateral = supportLateral;
            DefenseAdvance = defenseAdvance;
            TurningSpeed = turningSpeed;
            ActionInterval = actionInterval;
        }

        private static void Validate(float value)
        {
            if (value <= 0f || float.IsNaN(value) || float.IsInfinity(value))
            {
                throw new ArgumentOutOfRangeException(nameof(value));
            }
        }
    }
}