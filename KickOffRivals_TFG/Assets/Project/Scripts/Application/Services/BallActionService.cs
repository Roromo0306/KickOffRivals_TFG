using System;
using KickOffRivals.Domain.Models;

namespace KickOffRivals.Application.Services
{
    public sealed class BallActionService
    {
        private readonly IMatchService _match;
        private readonly IBallService _ball;
        private readonly float _passSpeed;
        private readonly float _shotSpeed;

        public BallActionService(IMatchService match, IBallService ball, float passSpeed, float shotSpeed)
        {
            _match = match ?? throw new ArgumentNullException(nameof(match));
            _ball = ball ?? throw new ArgumentNullException(nameof(ball));

            _passSpeed = passSpeed;
            _shotSpeed = shotSpeed;
        }

        public bool TryPass(int passerId, int targetId, FieldPosition origin, FieldPosition target, out BallKick kick)
        {
            kick = default;
            var match = _match.CurrentMatch;

            if (match == null || match.Ball.OwnerPlayerId != passerId || passerId == targetId)
            {
                return false;
            }

            if (!TryGetSide(match, passerId, out TeamSide passerSide) || !TryGetSide(match, targetId, out TeamSide targetSide) || passerSide != targetSide)
            {
                return false;
            }


            float dx = target.X - origin.X;
            float dz = target.Z - origin.Z;

            if (dx * dx + dz * dz < 0.01f)
                return false;

            if (!_ball.TryReleaseFrom(passerId))
            {
                return false;
            }


            kick = new BallKick(dx, dz, _passSpeed);
            return true;
        }

        public bool TryShoot(int shooterId, FieldPosition origin, out BallKick kick)
        {
            kick = default;

            var match = _match.CurrentMatch;

            if (match == null || match.Ball.OwnerPlayerId != shooterId || !TryGetSide(match, shooterId, out TeamSide side))
            {
                return false;
            }


            // Home ataca la portería derecha.
            float goalX = side == TeamSide.Home ? 14.2f : -14.2f;

            float dx = goalX - origin.X;
            float dz = -origin.Z;

            if (dx * dx + dz * dz < 0.01f)
            {
                return false;
            }

            if (!_ball.TryReleaseFrom(shooterId))
            {
                return false;
            }


            kick = new BallKick(dx, dz, _shotSpeed);
            return true;
        }

        private static bool TryGetSide(MatchModel match, int playerId, out TeamSide side)
        {
            foreach (var player in match.Home.Players)
            {
                if (player.Id == playerId)
                {
                    side = TeamSide.Home;
                    return true;
                }
            }

            foreach (var player in match.Away.Players)
            {
                if (player.Id == playerId)
                {
                    side = TeamSide.Away;
                    return true;
                }
            }

            side = default;
            return false;
        }
    }
}