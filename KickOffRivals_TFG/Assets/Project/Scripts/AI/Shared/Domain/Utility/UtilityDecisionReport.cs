
using System;
using System.Collections.Generic;
using System.Text;

namespace KickOffRivals.AI.Domain
{
    public sealed class UtilityScoredOption
    {
        public UtilityOption Option { get; }
        public float Score { get; }

        public UtilityScoredOption(UtilityOption option, float score)
        {
            Option = option ?? throw new ArgumentNullException(nameof(option));

            Score = score;
        }
    }

    public sealed class UtilityDecisionReport
    {
        public int PlayerId { get; }
        public BotTacticalState State { get; }
        public UtilityScoredOption Selected { get; }

        public IReadOnlyList<UtilityScoredOption> Ranked { get; }
        public IReadOnlyList<string> Rejected { get; }

        public BotDecision Decision => Selected.Option.Decision;

        public string SelectedId => Selected.Option.Id;

        public UtilityDecisionReport(int playerId, BotTacticalState state, UtilityScoredOption selected, IReadOnlyList<UtilityScoredOption> ranked, IReadOnlyList<string> rejected)
        {
            PlayerId = playerId;
            State = state;

            Selected = selected ?? throw new ArgumentNullException(nameof(selected));

            Ranked = ranked ?? throw new ArgumentNullException(nameof(ranked));

            Rejected = rejected ?? throw new ArgumentNullException(nameof(rejected));
        }

        public string ToDebugString()
        {
            var text = new StringBuilder();

            text.Append("[Utility AI] Bot ");
            text.Append(PlayerId);
            text.Append(" | ");
            text.Append(State);
            text.Append(" | Elegida: ");
            text.Append(SelectedId);
            text.Append(" = ");
            text.Append(Selected.Score.ToString("0.00"));

            text.Append(" | Opciones: ");

            for (int i = 0; i < Ranked.Count; i++)
            {
                if (i > 0)
                {
                    text.Append(", ");
                }

                text.Append(Ranked[i].Option.Id);
                text.Append("=");
                text.Append(Ranked[i].Score.ToString("0.00"));
            }

            if (Rejected.Count > 0)
            {
                text.Append(" | Rechazo: ");
                text.Append(Rejected[0]);
            }

            return text.ToString();
        }
    }
}
