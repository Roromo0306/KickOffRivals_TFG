
namespace KickOffRivals.Application.Services
{
    public interface IMatchActionService
    {
        // Pase normal.
        bool TryPass();

        // Pase con apuntado.
        bool TryPass(float aimHorizontal, float aimVertical);

        // Disparo normal.
        bool TryShoot();

        // Disparo con apuntado.
        bool TryShoot(float aimHorizontal, float aimVertical);
    }
}
