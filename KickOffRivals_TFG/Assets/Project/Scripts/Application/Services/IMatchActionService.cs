
namespace KickOffRivals.Application.Services
{
    public interface IMatchActionService
    {
        // Pase normal: utiliza la mirada del jugador.
        bool TryPass();

        // Pase apuntado: utiliza el vector del gesto.
        bool TryPass(float aimHorizontal, float aimVertical);

        // Disparo normal, sin modificaciones.
        bool TryShoot();
    }
}
