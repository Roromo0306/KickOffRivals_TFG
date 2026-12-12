
using System;

namespace KickOffRivals.Application.Services
{
    public enum TackleFeedback
    {
        None,
        Started,
        Success,
        Miss,
        Cooldown
    }

    public interface IMatchActionReadModel
    {
        event Action Changed;

        bool ControlledPlayerHasBall { get; }
        bool IsTackling { get; }

        float TackleCooldownRemaining { get; }
        float TackleCooldownDuration { get; }

        TackleFeedback LastTackleFeedback { get; }
    }
}
