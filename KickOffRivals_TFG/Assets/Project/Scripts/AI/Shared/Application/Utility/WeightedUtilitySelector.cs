
using System;
using System.Collections.Generic;
using KickOffRivals.AI.Domain;

namespace KickOffRivals.AI.Application
{
    public sealed class WeightedUtilitySelector : IUtilitySelector
    {
        private readonly UtilityCandidateFactory _factory;
        private readonly UtilityAISettings _settings;

        public WeightedUtilitySelector(BotSettings botSettings, UtilityAISettings utilitySettings)
        {
            _factory = new UtilityCandidateFactory(botSettings ?? throw new ArgumentNullException(nameof(botSettings)));

            _settings = utilitySettings ?? throw new ArgumentNullException(nameof(utilitySettings));
        }

        public UtilityDecisionReport Select(BotContext context, BotTacticalState state, string previousOptionId)
        {
            if (context == null)
            {
                throw new ArgumentNullException(nameof(context));
            }

            UtilityCandidateSet candidates = _factory.Generate(context, state);

            var scored = new List<UtilityScoredOption>(candidates.Valid.Count);

            foreach (UtilityOption option in candidates.Valid)
            {
                scored.Add(new UtilityScoredOption(
                    option,
                    CalculateScore(option)));
            }

            // Mayor puntuacion primero.
            scored.Sort((a, b) =>
            {
                int comparison = b.Score.CompareTo(a.Score);

                return comparison != 0 ? comparison : string.CompareOrdinal(a.Option.Id, b.Option.Id);
            });

            UtilityScoredOption selected = scored[0];

            // Si la decision anterior sigue siendo valida, pedimos una mejora suficiente para cambiar.
            if (!string.IsNullOrEmpty(previousOptionId))
            {
                foreach (UtilityScoredOption option in scored)
                {
                    if (option.Option.Id != previousOptionId)
                    {
                        continue;
                    }

                    if (selected.Score - option.Score < _settings.SwitchMargin)
                    {
                        selected = option;
                    }

                    break;
                }
            }

            return new UtilityDecisionReport(context.Self.Id, state, selected, scored, candidates.Rejected);
        }

        private float CalculateScore(UtilityOption option)
        {
            UtilityFactors f = option.Factors;

            float sum = f.Progress * _settings.ProgressWeight + f.Safety * _settings.SafetyWeight + f.Distance * _settings.DistanceWeight + f.Teamwork * _settings.TeamworkWeight + f.Urgency * _settings.UrgencyWeight;

            float score = sum / _settings.TotalWeight;

            float bias = 1f;

            switch (option.Decision.Action)
            {
                case BotActionType.Shoot:
                    bias = _settings.ShootBias;
                    break;

                case BotActionType.Pass:
                    bias = _settings.PassBias;
                    break;

                case BotActionType.Move:
                    bias = _settings.MoveBias;
                    break;

                case BotActionType.Tackle:
                    bias = _settings.TackleBias;
                    break;

                case BotActionType.Wait:
                    bias = 0.65f;
                    break;
            }

            return UtilityMetrics.Clamp01(score * bias);
        }
    }
}
