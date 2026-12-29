
using System;
using KickOffRivals.Application.Services;

namespace KickOffRivals.Presentation.ViewModels
{
    public sealed class Character01AbilityViewModel : IDisposable
    {
        private readonly ICharacterAbilityPort _abilities;

        public event Action Changed;

        public bool CanUseNormal => _abilities.CanActivateNormal;

        public bool CanUseUltimate => _abilities.CanActivateUltimate;

        public float UltimateFill => _abilities.UltimateCharge01;

        public string UltimateChargeText => $"{(int)Math.Round(UltimateFill * 100f)}%";

        public string NormalText
        {
            get
            {
                if (!_abilities.IsCharacterSelected)
                {
                    return "HABILIDAD";
                }

                if (_abilities.IsNormalArmed)
                {
                    return "PASE LISTO";
                }

                float remaining = _abilities.NormalCooldownRemaining;

                if (remaining > 0f)
                {
                    return $"{remaining:0.0}s";
                }

                return "PASE AL COMPAS";
            }
        }

        public string UltimateText => _abilities.IsUltimateActive ? "TODOS A UNA!" : "TODOS A UNA";

        public Character01AbilityViewModel(ICharacterAbilityPort abilities)
        {
            _abilities = abilities ?? throw new ArgumentNullException(nameof(abilities));

            _abilities.Changed += OnChanged;
        }

        public void ActivateNormal()
        {
            _abilities.TryActivateNormal();
        }

        public void ActivateUltimate()
        {
            _abilities.TryActivateUltimate();
        }

        private void OnChanged()
        {
            Changed?.Invoke();
        }

        public void Dispose()
        {
            _abilities.Changed -= OnChanged;
        }
    }
}
