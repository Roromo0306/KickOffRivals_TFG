
using System;
using KickOffRivals.Application.Services;

namespace KickOffRivals.Presentation.ViewModels
{
    public sealed class MatchActionsViewModel : IDisposable
    {
        private readonly IMatchActionService _actions;
        private readonly IMatchActionReadModel _readModel;

        public event Action Changed;

        public MatchActionsViewModel(
            IMatchActionService actions,
            IMatchActionReadModel readModel = null)
        {
            _actions = actions ??
                throw new ArgumentNullException(nameof(actions));

            _readModel = readModel;

            if (_readModel != null)
                _readModel.Changed += OnStateChanged;
        }

        public bool IsPassMode =>
            _readModel == null ||
            _readModel.ControlledPlayerHasBall;

        public string PrimaryActionLabel =>
            IsPassMode ? "PASS" : "TACKLE";

        public bool CanUsePrimaryAction =>
            _readModel == null ||         
            (!_readModel.IsTackling && IsPassMode ||
             _readModel.TackleCooldownRemaining <= 0.01f);

        public float CooldownFill
        {
            get
            {
                if (_readModel == null ||
                    IsPassMode ||
                    _readModel.TackleCooldownDuration <= 0f)
                    return 0f;

                return Math.Max(
                    0f,
                    Math.Min(
                        1f,
                        _readModel.TackleCooldownRemaining /
                        _readModel.TackleCooldownDuration));
            }
        }

        public string CooldownText
        {
            get
            {
                if (_readModel == null || IsPassMode)
                    return "";

                float remaining =
                    _readModel.TackleCooldownRemaining;

                if (remaining <= 0f)
                    return "";

                double rounded =
                    Math.Ceiling(remaining * 10.0) / 10.0;

                return $"{rounded:0.0}s";
            }
        }

        public string FeedbackText
        {
            get
            {
                if (_readModel == null)
                    return "";

                switch (_readModel.LastTackleFeedback)
                {
                    case TackleFeedback.Started:
                        return "ENTRADA";

                    case TackleFeedback.Success:
                        return "¡ROBO!";

                    case TackleFeedback.Miss:
                        return "FALLO";

                    case TackleFeedback.Cooldown:
                        return "RECARGANDO";

                    default:
                        return "";
                }
            }
        }

        // Nuevo comando contextual.
        public void PrimaryAction()
        {
            _actions.TryPrimaryAction();
        }

        public void PrimaryActionAimed(
            float horizontal,
            float vertical)
        {
            _actions.TryPrimaryAction(
                horizontal,
                vertical);
        }

        // Conservamos los comandos anteriores.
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

        private void OnStateChanged()
        {
            Changed?.Invoke();
        }

        public void Dispose()
        {
            if (_readModel != null)
                _readModel.Changed -= OnStateChanged;
        }
    }
}
