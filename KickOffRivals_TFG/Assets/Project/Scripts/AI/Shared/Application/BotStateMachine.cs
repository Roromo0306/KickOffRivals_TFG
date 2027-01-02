using System;
using KickOffRivals.AI.Domain;

namespace KickOffRivals.AI.Application
{
    public sealed class BotStateMachine
    {
        public BotTacticalState Current { get; private set; } = BotTacticalState.Defend;

        public event Action<BotTacticalState> Changed;

        public bool ChangeTo(BotTacticalState next)
        {
            if(!Enum.IsDefined(typeof(BotTacticalState), next))
            {
                throw new ArgumentOutOfRangeException(nameof(next));
            }

            if(next == Current)
            {
                return false;
            }

            Current = next;
            Changed?.Invoke(Current);

            return true;
        }
    }
}