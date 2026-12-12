namespace KickOffRivals.Application.Services
{
    public interface IBallService
    {
        bool TryTakePossession(int playerId);
        bool TryReleaseFrom(int playerId);

        bool TryStealPossesion(int attackerId, int victimId);
        void ReleaseBall();
    }
}