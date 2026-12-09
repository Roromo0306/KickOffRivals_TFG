using System;
using KickOffRivals.Application.Services;

namespace KickOffRivals.Presentation.ViewModels
{
    public sealed class MatchActionsViewModel
    {
        private readonly IMatchActionService _actions;

        public MatchActionsViewModel(IMatchActionService actions)
        {
            _actions = actions ?? throw new ArgumentNullException(nameof(actions));
        }

        public void Pass()
        {
            _actions.TryPass();
        }

        public void Shoot()
        {
            _actions.TryShoot();
        }
    }
}