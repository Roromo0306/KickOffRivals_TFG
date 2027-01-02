using System;
using KickOffRivals.AI.Domain;
using KickOffRivals.Domain.Models;

namespace KickOffRivals.AI.Application
{
    public sealed class BasicBotPolicy : IBotPolicy
    {
        private readonly BotSettings _settings;

        public BasicBotPolicy(BotSettings settings)
        {
            _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        }

        public BotDecision Decide(BotContext context, BotTacticalState state)
        {
            switch (state)
            {
                case BotTacticalState.Attack:
                    return DecideAttack(context);

                case BotTacticalState.Support:
                    return DecideSupport(context);

                case BotTacticalState.Recover:
                    return DecideRecover(context);

                case BotTacticalState.Defend:
                    return DecideDefend(context);

                default:
                    return BotDecision.Wait();
            }
        }

        private BotDecision DecideAttack(BotContext context)
        {
            FieldPosition position = context.Self.Position;

            // Cerca de la porteria rival, dispara.
            if (Distance(position, context.OpponentGoal) <= _settings.ShootingRange)
            {
                return BotDecision.ShootAt(context.OpponentGoal);
            }

            // Si recibe presion, busca un pase.
            if (IsUnderPressure(context) && TryFindPassTarget(context, out FieldPosition passTarget))
            {
                return BotDecision.PassTo(passTarget);
            }

            // En los demas casos conduce hacia la porteria.
            return BotDecision.MoveTo(context.OpponentGoal);
        }

        private BotDecision DecideSupport(BotContext context)
        {
            FieldPosition carrierPosition = context.BallPosition;

            if (context.BallOwnerId.HasValue && context.TryGetPlayer(context.BallOwnerId.Value, out BotPlayerSnapshot carrier))
            {
                carrierPosition = carrier.Position;
            }

            DirectionTo(carrierPosition, context.OpponentGoal, out float dx, out float dz);

            float side = context.TeamIndex % 2 == 0 ? 1f : -1f;

            // Avanza con el portador y se separa lateralmente de otros companeros.
            var target = new FieldPosition(carrierPosition.X + dx * _settings.SupportLead - dz * _settings.SupportLateral * side, carrierPosition.Z + dz * _settings.SupportLead + dx * _settings.SupportLateral * side);

            return BotDecision.MoveTo(target);
        }

        private BotDecision DecideRecover(BotContext context)
        {
            if (context.BallOwnerId.HasValue && context.TryGetPlayer(context.BallOwnerId.Value, out BotPlayerSnapshot owner) && owner.Side != context.Self.Side)
            {
                if (Distance(context.Self.Position, owner.Position) <= _settings.TackleRange)
                {
                    return BotDecision.Tackle(owner.Id, owner.Position);
                }

                return BotDecision.MoveTo(owner.Position);
            }

            // Si no hay propietario, ir a por el balon.
            return BotDecision.MoveTo(
                context.BallPosition);
        }

        private BotDecision DecideDefend(BotContext context)
        {
            // Mantiene una posicion entre su porteria y el lugar donde esta el balon.
            DirectionTo(context.OwnGoal, context.BallPosition, out float dx, out float dz);

            float lane = context.TeamIndex - 1f;

            var target = new FieldPosition(context.OwnGoal.X + dx * _settings.DefenseAdvance - dz * _settings.SupportLateral * lane, context.OwnGoal.Z + dz * _settings.DefenseAdvance + dx * _settings.SupportLateral * lane);

            return BotDecision.MoveTo(target);
        }

        private bool IsUnderPressure(BotContext context)
        {
            foreach (var player in context.Players)
            {
                if (player.Side == context.Self.Side)
                {
                    continue;
                }

                if (Distance(context.Self.Position, player.Position) <= _settings.PressureRange)
                {
                    return true;
                }
            }

            return false;
        }

        private bool TryFindPassTarget(BotContext context, out FieldPosition target)
        {
            target = default;

            float bestScore = float.NegativeInfinity;
            bool found = false;

            DirectionTo(context.Self.Position, context.OpponentGoal, out float forwardX, out float forwardZ);

            foreach (var player in context.Players)
            {
                if (player.Side != context.Self.Side || player.Id == context.Self.Id)
                {
                    continue;
                }

                float distance = Distance(context.Self.Position, player.Position);

                if (distance < 1f || distance > _settings.PassingRange)
                {
                    continue;
                }

                float dx = player.Position.X - context.Self.Position.X;

                float dz = player.Position.Z - context.Self.Position.Z;

                // Preferir companeros adelantados.
                float progress = dx * forwardX + dz * forwardZ;

                float score = progress - distance * 0.05f;

                if (!found || score > bestScore)
                {
                    found = true;
                    bestScore = score;
                    target = player.Position;
                }
            }

            return found;
        }

        private static void DirectionTo(FieldPosition from, FieldPosition to, out float dx, out float dz)
        {
            dx = to.X - from.X;
            dz = to.Z - from.Z;

            float length = (float)Math.Sqrt(dx * dx + dz * dz);

            if (length <= 0.0001f)
            {
                dx = 1f;
                dz = 0f;
                return;
            }

            dx /= length;
            dz /= length;
        }

        private static float Distance(FieldPosition a, FieldPosition b)
        {
            float dx = a.X - b.X;
            float dz = a.Z - b.Z;

            return (float)Math.Sqrt(dx * dx + dz * dz);
        }
    }
}
