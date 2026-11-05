using System;

namespace KickOffRivals.Application.FSM
{
    public sealed class MatchPhaseMachine
    {
        public MatchPhase Current { get; private set; } = MatchPhase.Intro;

        public event Action<MatchPhase> StateChanged;
        public bool CanChangeTo(MatchPhase next)
        {
            switch (Current)
            {
                case MatchPhase.Intro:
                    return next == MatchPhase.Playing || next == MatchPhase.Finished;
                case MatchPhase.Playing: 
                    return next == MatchPhase.GoalReset || next == MatchPhase.Finished;
                case MatchPhase.GoalReset:
                    return next == MatchPhase.Playing || next == MatchPhase.Finished;
                case MatchPhase.Finished:
                    return false;

                default:
                    return false;

            }
        }

        public bool TryChangeTo(MatchPhase next)
        {
            if (!CanChangeTo(next))
            {
                return false;
            }
            Current = next;
            StateChanged?.Invoke(next);

            return true;
        }
    }
}