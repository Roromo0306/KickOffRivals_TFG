
using System;

namespace KickOffRivals.AI.Domain
{
    public sealed class UtilityAISettings
    {
        public float ProgressWeight { get; }
        public float SafetyWeight { get; }
        public float DistanceWeight { get; }
        public float TeamworkWeight { get; }
        public float UrgencyWeight { get; }

        public float TotalWeight { get; }
        public float SwitchMargin { get; }

        public float ShootBias { get; }
        public float PassBias { get; }
        public float MoveBias { get; }
        public float TackleBias { get; }

        public UtilityAISettings(
            float progressWeight,
            float safetyWeight,
            float distanceWeight,
            float teamworkWeight,
            float urgencyWeight,
            float switchMargin,
            float shootBias,
            float passBias,
            float moveBias,
            float tackleBias)
        {
            ValidateWeight(progressWeight);
            ValidateWeight(safetyWeight);
            ValidateWeight(distanceWeight);
            ValidateWeight(teamworkWeight);
            ValidateWeight(urgencyWeight);
            ValidateWeight(switchMargin);

            ValidatePositive(shootBias);
            ValidatePositive(passBias);
            ValidatePositive(moveBias);
            ValidatePositive(tackleBias);

            float total = progressWeight + safetyWeight + distanceWeight + teamworkWeight + urgencyWeight;

            if (total <= 0f || float.IsInfinity(total))
            {
                throw new ArgumentException("La suma de pesos debe ser positiva.");
            }

            ProgressWeight = progressWeight;
            SafetyWeight = safetyWeight;
            DistanceWeight = distanceWeight;
            TeamworkWeight = teamworkWeight;
            UrgencyWeight = urgencyWeight;

            TotalWeight = total;
            SwitchMargin = switchMargin;

            ShootBias = shootBias;
            PassBias = passBias;
            MoveBias = moveBias;
            TackleBias = tackleBias;
        }

        private static void ValidateWeight(float value)
        {
            if (value < 0f || float.IsNaN(value) || float.IsInfinity(value))
            {
                throw new ArgumentOutOfRangeException(nameof(value));
            }
                
        }

        private static void ValidatePositive(float value)
        {
            if (value <= 0f || float.IsNaN(value) || float.IsInfinity(value))
            {
                throw new ArgumentOutOfRangeException(nameof(value));
            }
        }
    }
}
