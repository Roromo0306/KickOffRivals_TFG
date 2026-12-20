using System;

namespace KickOffRivals.Application.Services
{
    public interface IMatchSessionService
    {
        event Action Changed;

        float RemainingSeconds { get; }
        bool IsFinalRush { get; }
        bool IsPaused { get; }
        bool CanPause { get; }
        bool IsFinished { get; }

        bool TryPause();
        bool TryResume();
    }
}
