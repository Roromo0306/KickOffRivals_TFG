using System;
using KickOffRivals.AI.Domain;
using KickOffRivals.Domain.Models;

namespace KickOffRivals.AI.Application
{
    public sealed class UtilityCandidateFactory
    {
        private readonly BotSettings _settings;

        public UtilityCandidateFactory(BotSettings settings)
        {
            _settings = settings ??
                throw new ArgumentNullException(nameof(settings));
        }

        public UtilityCandidateSet Generate(
            BotContext context,
            BotTacticalState state)
        {
            var result = new UtilityCandidateSet();

            switch (state)
            {
                case BotTacticalState.Attack:
                    AddAttackOptions(context, result);
                    break;

                case BotTacticalState.Support:
                    AddSupportOptions(context, result);
                    break;

                case BotTacticalState.Recover:
                    AddRecoveryOptions(context, result);
                    break;

                case BotTacticalState.Defend:
                    AddDefenseOptions(context, result);
                    break;
            }

            if (result.Valid.Count == 0)
            {
                result.Valid.Add(new UtilityOption(
                    "wait",
                    BotDecision.Wait(),
                    new UtilityFactors(
                        0.2f, 0.5f, 0.5f, 0.3f, 0.2f)));
            }

            return result;
        }

        private void AddAttackOptions(
            BotContext context,
            UtilityCandidateSet result)
        {
            if (context.BallOwnerId != context.Self.Id)
            {
                result.Rejected.Add(
                    "Pass/Shoot: no tiene posesion");
                return;
            }

            FieldPosition self = context.Self.Position;
            float open = UtilityMetrics.OpenSpace(
                context, self, _settings.PressureRange);

            result.Valid.Add(new UtilityOption(
                "advance",
                BotDecision.MoveTo(context.OpponentGoal),
                new UtilityFactors(
                    0.72f, open, 0.65f, 0.45f, 0.45f)));

            if (!context.CanUseBallActions)
            {
                result.Rejected.Add(
                    "Pass/Shoot: cooldown de acciones");
                return;
            }

            float goalDistance = UtilityMetrics.Distance(
                self, context.OpponentGoal);

            if (goalDistance <= _settings.ShootingRange)
            {
                float proximity = UtilityMetrics.Clamp01(
                    1f - goalDistance / _settings.ShootingRange);

                float lane = UtilityMetrics.LineSafety(
                    context, self, context.OpponentGoal);

                float angle =
                    UtilityMetrics.ShotAngleQuality(context);

                result.Valid.Add(new UtilityOption(
                    "shoot:goal",
                    BotDecision.ShootAt(context.OpponentGoal),
                    new UtilityFactors(
                        proximity,
                        lane * 0.7f + angle * 0.3f,
                        proximity,
                        0.65f,
                        0.90f)));
            }
            else
            {
                result.Rejected.Add(
                    "Shoot: fuera de rango");
            }

            foreach (var teammate in context.Players)
            {
                if (teammate.Side != context.Self.Side ||
                    teammate.Id == context.Self.Id)
                    continue;

                FieldPosition predictedTarget =
                    new FieldPosition(
                        teammate.Position.X +
                        teammate.Velocity.X * 0.15f,
                        teammate.Position.Z +
                        teammate.Velocity.Z * 0.15f);

                float passDistance = UtilityMetrics.Distance(
                    self, predictedTarget);

                if (passDistance < 0.8f ||
                    passDistance > _settings.PassingRange)
                {
                    result.Rejected.Add(
                        $"Pass:{teammate.Id}: fuera de rango");
                    continue;
                }

                float lineSafety = UtilityMetrics.LineSafety(
                    context, self, predictedTarget);

                if (lineSafety < 0.12f)
                {
                    result.Rejected.Add(
                        $"Pass:{teammate.Id}: linea bloqueada");
                    continue;
                }

                float receiverSpace = UtilityMetrics.OpenSpace(
                    context,
                    teammate.Position,
                    _settings.PressureRange);

                float teammateGoalDistance =
                    UtilityMetrics.Distance(
                        teammate.Position,
                        context.OpponentGoal);

                float progress = UtilityMetrics.Clamp01(
                    0.5f +
                    (goalDistance - teammateGoalDistance) /
                    (_settings.PassingRange * 2f));

                float safePass =
                    receiverSpace * 0.55f +
                    lineSafety * 0.45f;

                float desiredPassDistance =
                    _settings.PassingRange * 0.5f;

                float distanceScore = UtilityMetrics.Clamp01(
                    1f -
                    Math.Abs(passDistance - desiredPassDistance) /
                    _settings.PassingRange);

                result.Valid.Add(new UtilityOption(
                    $"pass:{teammate.Id}",
                    BotDecision.PassTo(predictedTarget),
                    new UtilityFactors(
                        progress,
                        safePass,
                        distanceScore,
                        1f,
                        1f - open)));
            }
        }


        private void AddSupportOptions(
            BotContext context,
            UtilityCandidateSet result)
        {
            bool offensiveSupport = context.TeamHasBall;

            // Si hay posesion aliada, apoyamos al portador.
            // Si no, apoyamos cerca del balon.
            FieldPosition anchor = context.BallPosition;

            if (offensiveSupport &&
                context.BallOwnerId.HasValue &&
                context.TryGetPlayer(
                    context.BallOwnerId.Value,
                    out BotPlayerSnapshot carrier))
            {
                anchor = carrier.Position;
            }

            float dx;
            float dz;

            if (offensiveSupport)
            {
                // Desmarque hacia la porteria rival.
                UtilityMetrics.Direction(
                    anchor,
                    context.OpponentGoal,
                    out dx,
                    out dz);
            }
            else
            {
                // Cobertura por detras del balon.
                // Avanza con el recuperador sin abandonarlo.
                UtilityMetrics.Direction(
                    context.OpponentGoal,
                    anchor,
                    out dx,
                    out dz);
            }

            float forwardDistance = offensiveSupport
                ? _settings.SupportLead
                : _settings.SupportLead * 0.6f;

            float lateralDistance = offensiveSupport
                ? _settings.SupportLateral
                : _settings.SupportLateral * 0.8f;

            for (int i = 0; i < 2; i++)
            {
                float side = i == 0 ? -1f : 1f;

                var target = new FieldPosition(
                    anchor.X +
                    dx * forwardDistance -
                    dz * lateralDistance * side,

                    anchor.Z +
                    dz * forwardDistance +
                    dx * lateralDistance * side);

                float openSpace = UtilityMetrics.OpenSpace(
                    context,
                    target,
                    _settings.PressureRange);

                float separation = UtilityMetrics.TeamSeparation(
                    context,
                    target,
                    _settings.SupportLateral * 1.5f);

                float preferredSide =
                    context.TeamIndex % 2 == i
                        ? 1f
                        : 0.6f;

                float teamwork =
                    separation * 0.5f +
                    preferredSide * 0.5f;

                result.Valid.Add(new UtilityOption(
                    i == 0 ? "support:left" : "support:right",

                    BotDecision.MoveTo(target),

                    new UtilityFactors(
                        offensiveSupport ? 0.65f : 0.55f,
                        openSpace,
                        0.85f,
                        teamwork,
                        offensiveSupport ? 0.6f : 0.8f)));
            }
        }

        private void AddRecoveryOptions(
            BotContext context,
            UtilityCandidateSet result)
        {
            FieldPosition target = context.BallPosition;

            bool enemyOwner = false;
            int enemyId = 0;

            if (context.BallOwnerId.HasValue &&
                context.TryGetPlayer(
                    context.BallOwnerId.Value,
                    out BotPlayerSnapshot owner) &&
                owner.Side != context.Self.Side)
            {
                target = owner.Position;
                enemyId = owner.Id;
                enemyOwner = true;
            }

            float distance = UtilityMetrics.Distance(
                context.Self.Position, target);

            float proximity = UtilityMetrics.Clamp01(
                1f - distance / (_settings.PassingRange * 2f));

            result.Valid.Add(new UtilityOption(
                "recover:move",
                BotDecision.MoveTo(target),
                new UtilityFactors(
                    0.55f, 0.7f, proximity, 0.65f, 0.9f)));

            if (!enemyOwner)
            {
                result.Rejected.Add(
                    "Tackle: no hay rival con posesion");
                return;
            }

            if (distance > _settings.TackleRange)
            {
                result.Rejected.Add(
                    "Tackle: fuera de rango");
                return;
            }

            if (!context.CanUseBallActions ||
                !context.CanTackle)
            {
                result.Rejected.Add(
                    "Tackle: cooldown activo");
                return;
            }

            float tackleProximity =
                0.65f +
                0.35f * UtilityMetrics.Clamp01(
                    1f - distance / _settings.TackleRange);

            result.Valid.Add(new UtilityOption(
                $"tackle:{enemyId}",
                BotDecision.Tackle(enemyId, target),
                new UtilityFactors(
                    0.7f,
                    0.8f,
                    tackleProximity,
                    0.9f,
                    1f)));
        }

        private void AddDefenseOptions(
            BotContext context,
            UtilityCandidateSet result)
        {
            UtilityMetrics.Direction(
                context.OwnGoal,
                context.BallPosition,
                out float dx,
                out float dz);

            float lane = context.TeamIndex - 1f;

            var target = new FieldPosition(
                context.OwnGoal.X +
                dx * _settings.DefenseAdvance -
                dz * _settings.SupportLateral * lane,

                context.OwnGoal.Z +
                dz * _settings.DefenseAdvance +
                dx * _settings.SupportLateral * lane);

            float distance = UtilityMetrics.Distance(
                context.Self.Position, target);

            if (distance <= _settings.StopDistance)
            {
                result.Valid.Add(new UtilityOption(
                    "defend:hold",
                    BotDecision.Wait(),
                    new UtilityFactors(
                        0.8f, 1f, 1f, 1f, 0.6f)));

                return;
            }

            float open = UtilityMetrics.OpenSpace(
                context, target, _settings.PressureRange);

            result.Valid.Add(new UtilityOption(
                "defend:cover",
                BotDecision.MoveTo(target),
                new UtilityFactors(
                    0.65f, open, 0.8f, 0.9f, 0.7f)));
        }
    }
}
