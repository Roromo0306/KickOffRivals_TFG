
using System;
using System.Collections.Generic;
using KickOffRivals.Domain.Models;

namespace KickOffRivals.Application.Services
{
    public sealed class EmpoweredPassEffect : IAbilityEffect
    {
        private readonly Character01AbilitySettings _settings;

        private readonly Dictionary<int, float> _receiverBuffUntil = new Dictionary<int, float>();

        private float _passExpiresAt;
        private bool _armed;

        public bool IsArmed => _armed;

        public EmpoweredPassEffect(Character01AbilitySettings settings)
        {
            _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        }

        public void Activate(float now, FieldPosition origin)
        {
            _armed = true;

            _passExpiresAt = now + _settings.PassWindow;
        }

        public bool IsActive(float now)
        {
            return _armed && now < _passExpiresAt;
        }

        public void Cancel()
        {
            _armed = false;
        }

        public float ConsumePassMultiplier(float now)
        {
            if (!IsActive(now))
            {
                Cancel();
                return 1f;
            }

            // Solo se potencia el siguiente pase.
            _armed = false;

            return _settings.PassMultiplier;
        }

        public void BoostReceiver(int receiverId, float now)
        {
            float until = now + _settings.ReceiverBuffDuration;

            if (_receiverBuffUntil.TryGetValue(receiverId, out float previous))
            {
                until = Math.Max(previous, until);
            }

            _receiverBuffUntil[receiverId] = until;
        }

        public float GetReceiverMultiplier(int playerId, float now)
        {
            if (_receiverBuffUntil.TryGetValue(playerId, out float until) && now < until)
            {
                return _settings.ReceiverSpeedMultiplier;
            }

            return 1f;
        }
    }
}
