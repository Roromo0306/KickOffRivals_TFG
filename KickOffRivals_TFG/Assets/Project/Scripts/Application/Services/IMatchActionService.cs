
namespace KickOffRivals.Application.Services
{
    public interface IMatchActionService
    {
        // Boton contextual PASS / TACKLE.
        bool TryPrimaryAction();
        bool TryPrimaryAction(float aimHorizontal, float aimVertical);

        // Pase normal y dirigido existentes.
        bool TryPass();
        bool TryPass(float aimHorizontal, float aimVertical);

        // Disparo normal y dirigido existentes.
        bool TryShoot();
        bool TryShoot(float aimHorizontal, float aimVertical);
    }
}
