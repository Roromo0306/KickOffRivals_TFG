using System;
using KickOffRivals.Application.FSM;
using KickOffRivals.Domain.Models;

namespace KickOffRivals.Application.Services
{
    public sealed class MatchSessionService : IMatchSessionService, IDisposable
    {
        private readonly MatchClock _clock;
        private readonly MatchPhaseMachine _phase;
        private readonly INavigationService _navigation;

        private bool _resultsRequested;

        public event Action Changed;

        public float RemainingSeconds => _clock.RemainingSeconds;

        public bool IsFinalRush => _clock.IsFinalRush;

        public bool IsPaused => _phase.Current == MatchPhase.Paused;

        public bool CanPause => _phase.Current == MatchPhase.Playing || _phase.Current == MatchPhase.GoalReset;

        public bool IsFinished => _clock.IsFinished || _phase.Current == MatchPhase.Finished;

        public MatchSessionService(MatchClock clock, MatchPhaseMachine phase, INavigationService navigation)
        {
            _clock = clock ?? throw new ArgumentNullException(nameof(clock));

            _phase = phase ?? throw new ArgumentNullException(nameof(phase));

            _navigation = navigation ?? throw new ArgumentNullException(nameof(navigation));

            _clock.Changed += OnStateChanged;
            _clock.Completed += OnTimeExpired;
            _phase.StateChanged += OnPhaseChanged;
        }

        public void Tick(float deltaTime)
        {
            if (_resultsRequested ||(_phase.Current != MatchPhase.Playing && _phase.Current != MatchPhase.GoalReset))
            {
                return;
            }

            _clock.Tick(deltaTime);
        }

        public bool TryPause()
        {
            return _phase.TryPause();
        }

        public bool TryResume()
        {
            return _phase.TryResume();
        }

        private void OnStateChanged()
        {
            Changed?.Invoke();
        }

        private void OnPhaseChanged(MatchPhase phase)
        {
            Changed?.Invoke();
        }

        private void OnTimeExpired()
        {
            if (_resultsRequested)
            {
                return;
            }
            _resultsRequested = true;

            _phase.TryChangeTo(MatchPhase.Finished);

            _navigation.ShowResults();
        }

        public void Dispose()
        {
            _clock.Changed -= OnStateChanged;
            _clock.Completed -= OnTimeExpired;
            _phase.StateChanged -= OnPhaseChanged;
        }
    }
}
