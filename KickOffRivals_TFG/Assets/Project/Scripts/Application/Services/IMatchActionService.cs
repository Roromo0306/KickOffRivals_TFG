namespace KickOffRivals.Application.Services
{
    public interface IMatchActionService
    {
        bool TryPass();
        bool TryShoot();
    }
}