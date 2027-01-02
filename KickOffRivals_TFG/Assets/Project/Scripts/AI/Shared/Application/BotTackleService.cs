using System;
using System.Collections.Generic;

namespace KickOffRivals.AI.Application
{
    public sealed class BotTackleService
    {
        private readonly float _range;
        private readonly float _cooldown;
        private float _cooldownMultiplier = 1f;

        private readonly Dictionary<int, float> _readyAt = new Dictionary<int, float>();

        public BotTackleService( float range, float cooldown)
        {
            if (range <= 0f || cooldown <= 0f || float.IsNaN(range) || float.IsNaN(cooldown) || float.IsInfinity(range) || float.IsInfinity(cooldown))
            {
                throw new ArgumentOutOfRangeException();
            }

            _range = range;
            _cooldown = cooldown;
        }


        public void SetCooldownMultiplier(float multiplier, float now)
        {
            if (multiplier <= 0f || float.IsNaN(multiplier) || float.IsInfinity(multiplier))
            {
                throw new ArgumentOutOfRangeException(nameof(multiplier));
            }

            if (Math.Abs(multiplier - _cooldownMultiplier) < 0.0001f)
            {
                return;
            }
            var ids = new List<int>(_readyAt.Keys);

            foreach (int id in ids)
            {
                if (_readyAt[id] <= now)
                {
                    continue;
                }

                float remaining = _readyAt[id] - now;

                _readyAt[id] = now + remaining * (multiplier / _cooldownMultiplier);
            }

            _cooldownMultiplier = multiplier;
        }

        public bool IsReady(int playerId, float now)
        {
            if(playerId <= 0 || now <= 0 || float.IsNaN(now) || float.IsInfinity(now)) 
            {
                return false;
            }

            return !_readyAt.TryGetValue(playerId, out float readyAt) || now >= readyAt;
        }

        public bool TryStart(int playerId, float distance, float now)
        {
            if (playerId <= 0 || distance < 0f || float.IsNaN(distance) || float.IsInfinity(distance) || float.IsNaN(now) || float.IsInfinity(now) || now < 0f || distance > _range)
            {
                return false;
            }

            if (_readyAt.TryGetValue(playerId, out float readyAt) && now < readyAt)
            {
                return false;
            }

            _readyAt[playerId] = now + _cooldown * _cooldownMultiplier;

            return true;
        }
    }
}
