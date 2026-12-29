using System;

namespace KickOffRivals.Application.Services
{
    public interface ICharacterAbilityPort
    {
        event Action Changed;

        bool IsCharacterSelected { get; }

        bool IsNormalArmed { get; }
        bool CanActivateNormal { get; }
        float NormalCooldownRemaining { get; }

        bool CanActivateUltimate { get; }
        bool IsUltimateActive { get; }
        float UltimateCharge01 { get; }

        bool TryActivateNormal();
        bool TryActivateUltimate();
    }
}