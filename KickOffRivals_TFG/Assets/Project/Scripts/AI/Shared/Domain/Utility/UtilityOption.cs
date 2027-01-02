
using System;
using System.Collections.Generic;

namespace KickOffRivals.AI.Domain
{
    public readonly struct UtilityFactors
    {
        public float Progress { get; }
        public float Safety { get; }
        public float Distance { get; }
        public float Teamwork { get; }
        public float Urgency { get; }

        public UtilityFactors(float progress, float safety, float distance, float teamwork, float urgency)
        {
            Progress = Clamp01(progress);
            Safety = Clamp01(safety);
            Distance = Clamp01(distance);
            Teamwork = Clamp01(teamwork);
            Urgency = Clamp01(urgency);
        }

        private static float Clamp01(float value)
        {
            if (float.IsNaN(value))
            {
                return 0f;
            }

            return Math.Max(0f, Math.Min(1f, value));
        }
    }

    public sealed class UtilityOption
    {
        public string Id { get; }
        public BotDecision Decision { get; }
        public UtilityFactors Factors { get; }

        public UtilityOption(string id, BotDecision decision, UtilityFactors factors)
        {
            if (string.IsNullOrEmpty(id))
            {
                throw new ArgumentException(nameof(id));
            }

            Id = id;
            Decision = decision;
            Factors = factors;
        }
    }

    public sealed class UtilityCandidateSet
    {
        public List<UtilityOption> Valid { get; } = new List<UtilityOption>();

        public List<string> Rejected { get; } = new List<string>();
    }
}
