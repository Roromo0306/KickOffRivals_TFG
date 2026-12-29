using KickOffRivals.Domain.Models;

namespace KickOffRivals.Application.Services
{
    public interface IAbilityEffect
    {
        bool IsActive(float now);

        void Activate(float now, FieldPosition origin);
    }
}