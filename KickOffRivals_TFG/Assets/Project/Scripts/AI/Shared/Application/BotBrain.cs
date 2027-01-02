using System;
using KickOffRivals.AI.Domain;

namespace KickOffRivals.AI.Application
{
    public sealed class BotBrain
    {
        private readonly IBotPolicy _policy;
        private readonly BotTeamCoordinator _coordinator;
        private readonly BotStateMachine _fsm;

        public BotTacticalState CurrentState => _fsm.Current;

        public BotBrain(IBotPolicy policy, BotTeamCoordinator coordinator)
        {
            _policy = policy ?? throw new ArgumentNullException(nameof(policy));

            _coordinator = coordinator ?? throw new ArgumentNullException(nameof(coordinator));

            _fsm = new BotStateMachine();
        }

        public BotDecision Think(BotContext context)
        {
            if (context == null)
            {
                throw new ArgumentNullException(nameof(context));
            }

            BotTacticalState nextState = _coordinator.ChooseState(context);

            _fsm.ChangeTo(nextState);

            return _policy.Decide(context, _fsm.Current);
        }
    }
}
