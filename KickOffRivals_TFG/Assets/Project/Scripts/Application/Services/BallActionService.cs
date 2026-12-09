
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

        public BallActionService(
            IMatchService match,
            IBallService ball,
            float passSpeed,
            float shotSpeed)
        {
            _match = match ??
                throw new ArgumentNullException(nameof(match));

            _ball = ball ??
                throw new ArgumentNullException(nameof(ball));

            if (!IsValidSpeed(passSpeed) ||
                !IsValidSpeed(shotSpeed))
            {
                throw new ArgumentOutOfRangeException(
                    nameof(passSpeed));
            }

            _passSpeed = passSpeed;
            _shotSpeed = shotSpeed;
        }

        // NUEVO: pasar en la dirección del jugador.
        public bool TryPass(
            int passerId,
            float directionX,
            float directionZ,
            out BallKick kick)
        {
            kick = default;

            var match = _match.CurrentMatch;

            if (match == null ||
                match.Ball.OwnerPlayerId != passerId ||
                !TryGetSide(match, passerId, out _) ||
                !IsValidDirection(directionX, directionZ))
            {
                return false;
            }

            if (!_ball.TryReleaseFrom(passerId))
                return false;

            kick = new BallKick(
                directionX,
                directionZ,
                _passSpeed);

            return true;
        }

        // NUEVO: disparar en la dirección del jugador.
        public bool TryShoot(
            int shooterId,
            float directionX,
            float directionZ,
            out BallKick kick)
        {
            kick = default;

            var match = _match.CurrentMatch;

            if (match == null ||
                match.Ball.OwnerPlayerId != shooterId ||
                !TryGetSide(match, shooterId, out _) ||
                !IsValidDirection(directionX, directionZ))
            {
                return false;
            }

            if (!_ball.TryReleaseFrom(shooterId))
                return false;

            kick = new BallKick(
                directionX,
                directionZ,
                _shotSpeed);

            return true;
        }

        // Compatibilidad con los tests anteriores de W04.
        // El gameplay nuevo no utiliza este método.
        public bool TryPass(
            int passerId,
            int targetId,
            FieldPosition origin,
            FieldPosition target,
            out BallKick kick)
        {
            kick = default;

            var match = _match.CurrentMatch;

            if (match == null ||
                passerId == targetId ||
                !TryGetSide(match, passerId, out TeamSide side) ||
                !TryGetSide(match, targetId, out TeamSide targetSide) ||
                side != targetSide)
            {
                return false;
            }

            return TryPass(
                passerId,
                target.X - origin.X,
                target.Z - origin.Z,
                out kick);
        }

        // Compatibilidad con los tests anteriores de W04.
        // El gameplay nuevo no utiliza este método.
        public bool TryShoot(
            int shooterId,
            FieldPosition origin,
            out BallKick kick)
        {
            kick = default;

            var match = _match.CurrentMatch;

            if (match == null ||
                !TryGetSide(match, shooterId, out TeamSide side))
            {
                return false;
            }

            float goalX =
                side == TeamSide.Home ? 14.2f : -14.2f;

            return TryShoot(
                shooterId,
                goalX - origin.X,
                -origin.Z,
                out kick);
        }

        private static bool IsValidSpeed(float speed)
        {
            return speed > 0f &&
                   !float.IsNaN(speed) &&
                   !float.IsInfinity(speed);
        }

        private static bool IsValidDirection(float x, float z)
        {
            if (float.IsNaN(x) || float.IsNaN(z) ||
                float.IsInfinity(x) || float.IsInfinity(z))
            {
                return false;
            }

            double lengthSquared =
                (double)x * x + (double)z * z;

            return lengthSquared > 0.0001;
        }

        private static bool TryGetSide(
            MatchModel match,
            int playerId,
            out TeamSide side)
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
