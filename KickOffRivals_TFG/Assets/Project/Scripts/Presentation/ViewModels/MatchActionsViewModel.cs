
using System;
using KickOffRivals.Application.Services;

namespace KickOffRivals.Presentation.ViewModels
{
    public sealed class MatchActionsViewModel
    {
        private readonly IMatchActionService _actions;

        public MatchActionsViewModel(IMatchActionService actions)
        {
            _actions = actions ??
                throw new ArgumentNullException(nameof(actions));
        }

        // Pulsacion normal.
        public void Pass()
        {
            _actions.TryPass();
        }

        // Pase con direccion elegida por el usuario.
        public void PassAimed(float horizontal, float vertical)
        {
            _actions.TryPass(horizontal, vertical);
        }

        public void Shoot()
        {
            _actions.TryShoot();
        }
    }
}
