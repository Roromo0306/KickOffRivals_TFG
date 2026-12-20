using System;
using KickOffRivals.Application.Services;

namespace KickOffRivals.Presentation.ViewModels
{
    public sealed class MatchSessionViewModel : IDisposable
    {
        private readonly IMatchSessionService _session;
        public event Action Changed;

        public string ClockText
        {
            get
            {
                int seconds = Math.Max(0, (int)Math.Ceiling( _session.RemainingSeconds));

                return $"{seconds / 60}:{seconds % 60:00}";
            }
        }

        public bool IsFinalRush => _session.IsFinalRush;

        public string RushLabel => IsFinalRush ? "FINAL RUSH!" : "";

        public bool IsPaused => _session.IsPaused;
        public bool CanPause => _session.CanPause;

        public MatchSessionViewModel(IMatchSessionService session)
        {
            _session = session ?? throw new ArgumentNullException(nameof(session));

            _session.Changed += OnSessionChanged;
        }

        public void Pause()
        {
            _session.TryPause();
        }

        public void Resume()
        {
            _session.TryResume();
        }

        private void OnSessionChanged()
        {
            Changed?.Invoke();
        }

        public void Dispose()
        {
            _session.Changed -= OnSessionChanged;
        }
    }
}
 