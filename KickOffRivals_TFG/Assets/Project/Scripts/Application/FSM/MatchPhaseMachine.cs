using System;

namespace KickOffRivals.Application.FSM
{
    public sealed class MatchPhaseMachine
    {
        private MatchPhase _phaseBeforePause;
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
                case MatchPhase.Paused:
                    return next ==MatchPhase.Finished;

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

        public bool TryPause()
        {
            if (Current != MatchPhase.Playing && Current != MatchPhase.GoalReset)
            {
                return false;
            }   

            _phaseBeforePause = Current;

            Current = MatchPhase.Paused;
            StateChanged?.Invoke(Current);

            return true;
        }

        public bool TryResume()
        {
            if (Current != MatchPhase.Paused)
            {
                return false;
            }

            Current = _phaseBeforePause;
            StateChanged?.Invoke(Current);

            return true;
        }
    }
}