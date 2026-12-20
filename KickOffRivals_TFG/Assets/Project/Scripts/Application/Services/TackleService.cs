
using System;
using System.Collections.Generic;
using KickOffRivals.Domain.Models;

namespace KickOffRivals.Application.Services
{
    public sealed class TackleService
    {
        private readonly IMatchService _match;
        private readonly IBallService _ball;
        private readonly TackleRules _rules;

        private readonly Dictionary<int, float> _readyAt = new Dictionary<int, float>();

        private readonly HashSet<int> _active = new HashSet<int>();

        private float _cooldownMultiplier = 1f; 

        public TackleRules Rules => _rules;

        public TackleService(IMatchService match, IBallService ball,TackleRules rules)
        {
            _match = match ?? throw new ArgumentNullException(nameof(match));

            _ball = ball ?? throw new ArgumentNullException(nameof(ball));

            _rules = rules ?? throw new ArgumentNullException(nameof(rules));
        }

        public void SetCooldownMultiplier(float multiplier, float now)
        {
            if (float.IsNaN(multiplier) || float.IsInfinity(multiplier) || multiplier <= 0f || float.IsNaN(now) || float.IsInfinity(now))
            {
                throw new ArgumentOutOfRangeException(nameof(multiplier));
            }

            if (Math.Abs(multiplier - _cooldownMultiplier) < 0.0001f)
            {
                return;
            }

            float ratio = multiplier / _cooldownMultiplier;

            var playerIds = new List<int>(_readyAt.Keys);

            foreach (int id in playerIds)
            {
                float readyAt = _readyAt[id];

                if (readyAt > now)
                {
                    _readyAt[id] = now + (readyAt - now) * ratio;
                }
            }

            _cooldownMultiplier = multiplier;
        }

        public float GetCooldownRemaining(int playerId,float now)
        {
            if (!_readyAt.TryGetValue(playerId, out float readyTime))
            {
                return 0f;
            }

            return Math.Max(0f, readyTime - now);
        }

        public bool TryStart(int attackerId, float now)
        {
            var match = _match.CurrentMatch;

            if (match == null || !match.ContainsPlayer(attackerId) || match.Ball.OwnerPlayerId == attackerId || float.IsNaN(now) || float.IsInfinity(now) || _active.Contains(attackerId) || GetCooldownRemaining(attackerId, now) > 0f)
            {
                return false;
            }

            _active.Add(attackerId);
         
            _readyAt[attackerId] = now + _rules.CooldownSeconds;

            return true;
        }

        public bool TrySteal(int attackerId, int victimId, FieldPosition attacker, FieldPosition victim, float directionX, float directionZ)
        {
            if (!_active.Contains(attackerId))
            {
                return false;
            }     

            var match = _match.CurrentMatch;

            if (match == null || match.Ball.OwnerPlayerId != victimId)
            {
                return false;
            }

            double dx = victim.X - attacker.X;
            double dz = victim.Z - attacker.Z;

            double distanceSquared = dx * dx + dz * dz;
            double maxRangeSquared = (double)_rules.Range * _rules.Range;

            if (distanceSquared > maxRangeSquared)
            {
                return false;
            }       

            double directionSquared = (double)directionX * directionX + (double)directionZ * directionZ;

            if (directionSquared < 0.0001 || double.IsNaN(directionSquared) || double.IsInfinity(directionSquared))
            {
                return false;
            }

            if (distanceSquared > 0.0001)
            {
                double dot = (dx * directionX + dz * directionZ) / Math.Sqrt(distanceSquared * directionSquared);

                if (dot < _rules.MinimumFacingDot)
                {
                    return false;
                }
             
            }

            if (!_ball.TryStealPossesion(attackerId, victimId))
            {
                return false;
            }

            _active.Remove(attackerId);
            return true;
        }

        public void Finish(int attackerId)
        {
            _active.Remove(attackerId);
        }
    }
}
