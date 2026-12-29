namespace KickOffRivals.Application.Services
{
    public interface IMatchAbilityBridge
    {
        float ConsumePassMultiplier(int passerId, float now);

        void NotifyBallReceived(int passerId, int receiverId, bool wasEmpowered, float now);

        void NotifySuccessfulTackle(int playerId, float now);

    }
}