using System;
using System.Collections.Generic;
using KickOffRivals.Domain.Models;

namespace KickOffRivals.Application.Services
{
    public sealed class AbilityService
    {

        private readonly AbilityRuntimeModel _state;
        private readonly float _normalCooldown;

        private float _cooldownMultiplier = 1f;

        public float UltimateCharge01 => _state.UltimateCharge01;

        public AbilityService(AbilityRuntimeModel state, float normalCooldown)
        {
            _state = state ?? throw new ArgumentNullException(nameof(state));

            if (!IsPositiveFinite(normalCooldown))
            {
                throw new ArgumentOutOfRangeException(nameof(normalCooldown));
            }

            _normalCooldown = normalCooldown;
        }

        public float GetNormalCooldownRemaining(float now)
        {
            return Math.Max(0f,_state.NormalReadyAt - now);
        }

        public bool TryActivateNormal(float now, bool requirementsMet)
        {
            if(!requirementsMet || !IsValidTime(now) || GetNormalCooldownRemaining(now) > 0f)
            {
                return false;
            }

            _state.NormalReadyAt = now +_normalCooldown * _cooldownMultiplier;

            return true;
        }

        public bool AddUltimateCharge(float amount)
        {
            if (!IsPositiveFinite(amount))
            {
                return false;
            }

            float previous = _state.UltimateCharge01;
            _state.UltimateCharge01 = Math.Min(1f, previous + amount);

            return _state.UltimateCharge01 > previous;
        }

        public bool TryActivateUltimate(bool requirementsMet)
        {
            if(!requirementsMet ||_state.UltimateCharge01 < 0.9999f)
            {
                return false;
            }

            _state.UltimateCharge01 = 0f;
            return true;
        }

        public void SetCooldownMultiplier(float multiplier, float now)
        {
            if(!IsPositiveFinite(multiplier) || !IsValidTime(now))
            {
                throw new ArgumentOutOfRangeException(nameof(multiplier));
            }

            if(Math.Abs(multiplier - _cooldownMultiplier) < 0.0001f)
            {
                return;
            }

            if(_state.NormalReadyAt > now)
            {
                float remaining = _state.NormalReadyAt - now;

                _state.NormalReadyAt = now + remaining * (multiplier / _cooldownMultiplier);
            }

            _cooldownMultiplier = multiplier;

        }

        private static bool IsPositiveFinite(float value)
        {
            return value > 0f && !float.IsNaN(value) && !float.IsInfinity(value);
        }

        private static bool IsValidTime(float value)
        {
            return value >= 0f && !float.IsNaN(value) && !float.IsInfinity(value);
        }
    }
}
