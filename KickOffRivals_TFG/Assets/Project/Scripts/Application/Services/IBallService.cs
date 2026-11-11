namespace KickOffRivals.Application.Services
{
    public interface IBallService
    {
        bool TryTakePossession(int playerId);
        bool TryReleaseFrom(int playerId);
        void ReleaseBall();
    }
}