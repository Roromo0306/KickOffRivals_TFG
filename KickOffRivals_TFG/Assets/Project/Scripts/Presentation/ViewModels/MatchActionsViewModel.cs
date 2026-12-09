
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

        public void Pass()
        {
            _actions.TryPass();
        }

        public void PassAimed(
            float horizontal,
            float vertical)
        {
            _actions.TryPass(horizontal, vertical);
        }

        public void Shoot()
        {
            _actions.TryShoot();
        }

        public void ShootAimed(
            float horizontal,
            float vertical)
        {
            _actions.TryShoot(horizontal, vertical);
        }
    }
}
