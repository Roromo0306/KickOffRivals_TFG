
using System;
using System.Collections.Generic;
using KickOffRivals.AI.Domain;

namespace KickOffRivals.AI.Application
{
    public sealed class UtilityBotPolicy : IBotPolicy
    {
        private readonly IUtilitySelector _selector;

        private readonly Dictionary<int, string> _previousChoices = new Dictionary<int, string>();

        private readonly Dictionary<int, BotTacticalState> _states = new Dictionary<int, BotTacticalState>();

        private readonly Dictionary<int, UtilityDecisionReport> _reports = new Dictionary<int, UtilityDecisionReport>();

        public UtilityBotPolicy(IUtilitySelector selector)
        {
            _selector = selector ?? throw new ArgumentNullException(nameof(selector));
        }

        public BotDecision Decide(BotContext context, BotTacticalState state)
        {
            if (context == null)
            {
                throw new ArgumentNullException(nameof(context));
            }

            int playerId = context.Self.Id;

            string previousId = null;

            // No conservar la decision anterior cuando la FSM cambia de estado tactico.
            if (_states.TryGetValue(playerId, out var previousState) && previousState == state)
            {
                _previousChoices.TryGetValue(playerId, out previousId);
            }

            UtilityDecisionReport report = _selector.Select(context, state, previousId);

            _previousChoices[playerId] = report.SelectedId;
            _states[playerId] = state;
            _reports[playerId] = report;

            return report.Decision;
        }

        public bool TryGetReport(int playerId, out UtilityDecisionReport report)
        {
            return _reports.TryGetValue(playerId, out report);
        }
    }
}
