using System;
using KickOffRivals.Domain.Models;

namespace KickOffRivals.Application.Services
{
    public sealed class Character01AbilityKit
    {
        private readonly int _characterId;
        private readonly Character01AbilitySettings _settings;

        private readonly AbilityService _abilities;
        private readonly EmpoweredPassEffect _normal;
        private readonly SpeedBoostZoneEffect _ultimate;

        public event Action Changed;

        public float UltimateCharge01 => _abilities.UltimateCharge01;

        public bool IsNormalArmed => _normal.IsArmed;

        public FieldPosition UltimateCenter => _ultimate.Center;

        public float UltimateRadius => _ultimate.Radius;

        public Character01AbilityKit(int characterId, Character01AbilitySettings settings)
        {
            if (characterId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(characterId));
            }

            _characterId = characterId;

            _settings = settings ?? throw new ArgumentNullException(nameof(settings));

            _abilities = new AbilityService(new AbilityRuntimeModel(), settings.NormalCooldown);

            _normal = new EmpoweredPassEffect(settings);
            _ultimate = new SpeedBoostZoneEffect(settings);
        }

        public float NormalCooldownRemaining(float now)
        {
            return _abilities.GetNormalCooldownRemaining(now);
        }

        public bool CanActivateNormal(float now,bool hasPossession)
        {
            return hasPossession && !_normal.IsArmed && NormalCooldownRemaining(now) <= 0f;
        }

        public bool TryActivateNormal(float now, bool hasPossession)
        {
            if (!CanActivateNormal(now, hasPossession))
            {
                return false;
            }

            if (!_abilities.TryActivateNormal(now, true))
            {
                return false;
            }

            _normal.Activate(now, default);

            Changed?.Invoke();
            return true;
        }

        public float ConsumePassMultiplier(int passerId, float now)
        {
            if (passerId != _characterId || !_normal.IsActive(now))
            {
                return 1f;
            }

            float multiplier = _normal.ConsumePassMultiplier(now);

            Changed?.Invoke();

            return multiplier;
        }

        public void Tick(float now, bool hasPossession)
        {
            if (!_normal.IsArmed)
            {
                return;
            }

            // La habilidad caduca o se cancela si pierde la posesion.
            if (!hasPossession || !_normal.IsActive(now))
            {
                _normal.Cancel();
                Changed?.Invoke();
            }
        }

        public void OnPassReceived(int passerId,int receiverId, bool isTeammate, bool wasEmpowered, float now)
        {
            if (passerId != _characterId || receiverId == passerId || !isTeammate)
            {
                return;
            }

            // Un pase correcto carga la ultimate.
            _abilities.AddUltimateCharge(_settings.PassCharge);

            // El bonus del receptor solo se aplica si el pase estaba potenciado.
            if (wasEmpowered)
            {
                _normal.BoostReceiver(receiverId, now);
            }

            Changed?.Invoke();
        }

        public void OnSuccessfulTackle(int playerId)
        {
            if (playerId != _characterId)
            {
                return;
            }

            if (_abilities.AddUltimateCharge(_settings.TackleCharge))
            {
                Changed?.Invoke();
            }
        }

        public bool CollectOrb(int playerId)
        {
            if (playerId != _characterId)
            {
                return false;
            }

            if (!_abilities.AddUltimateCharge(_settings.OrbCharge))
            {
                return false;
            }

            Changed?.Invoke();
            return true;
        }

        public bool IsUltimateActive(float now)
        {
            return _ultimate.IsActive(now);
        }

        public bool CanActivateUltimate(float now)
        {
            return UltimateCharge01 >= 0.9999f && !IsUltimateActive(now);
        }

        public bool TryActivateUltimate(float now, FieldPosition position)
        {
            if (!CanActivateUltimate(now))
            {
                return false;
            }

            if (!_abilities.TryActivateUltimate(true))
            {
                return false;
            }

            _ultimate.Activate(now, position);

            Changed?.Invoke();

            return true;
        }

        public void UpdateUltimateCenter(float now, FieldPosition position)
        {
            _ultimate.UpdateCenter(position, now);
        }

        public float GetSpeedMultiplier(int playerId, FieldPosition position, float now)
        {
            float receiverBuff = _normal.GetReceiverMultiplier(playerId, now);

            float zoneBuff = _ultimate.GetSpeedMultiplier(position, now);

            // Los bonus de las dos habilidades no se multiplican entre si.
            return Math.Max(receiverBuff, zoneBuff);
        }

        public void SetCooldownMultiplier(float multiplier, float now)
        {
            _abilities.SetCooldownMultiplier(multiplier, now);

            Changed?.Invoke();
        }
    }
}
