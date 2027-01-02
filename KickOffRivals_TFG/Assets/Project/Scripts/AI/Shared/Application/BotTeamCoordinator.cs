using KickOffRivals.AI.Domain;
using KickOffRivals.Domain.Models;

namespace KickOffRivals.AI.Application
{
    public sealed class BotTeamCoordinator
    {

        public BotTacticalState ChooseState(BotContext context)
        {
            // El propietario ataca.
            if (context.BallOwnerId == context.Self.Id)
            {
                return BotTacticalState.Attack;
            }

            // Si nuestro equipo tiene el balón, los compañeros buscan desmarcarse.
            if (context.TeamHasBall)
            {
                return BotTacticalState.Support;
            }

            // Sin posesión: un jugador recupera, otro le apoya y el resto defiende.
            FindRecoveryRoles(context, out int recoverId, out int supportId);

            if (context.Self.Id == recoverId)
            {
                return BotTacticalState.Recover;
            }

            if (context.Self.Id == supportId)
            {
                return BotTacticalState.Support;
            }

            return BotTacticalState.Defend;
        }

        private static void FindRecoveryRoles(BotContext context, out int recoverId, out int supportId)
        {
            recoverId = 0;
            supportId = 0;

            float firstDistance = float.MaxValue;
            float secondDistance = float.MaxValue;

            foreach (var player in context.Players)
            {
                if (player.Side != context.Self.Side)
                {
                    continue;
                }

                // Nunca asignar tareas a Character01, que pertenece al jugador humano.
                if (player.Id == context.HumanPlayerId)
                {
                    continue;
                }

                float distance = DistanceSquared(player.Position, context.BallPosition);

                bool isFirst = distance < firstDistance || (distance == firstDistance && (recoverId == 0 || player.Id < recoverId));

                if (isFirst)
                {
                    secondDistance = firstDistance;
                    supportId = recoverId;

                    firstDistance = distance;
                    recoverId = player.Id;
                    continue;
                }

                bool isSecond = distance < secondDistance || (distance == secondDistance && (supportId == 0 || player.Id < supportId));

                if (isSecond)
                {
                    secondDistance = distance;
                    supportId = player.Id;
                }
            }
        }


        private static float DistanceSquared(FieldPosition a, FieldPosition b)
        {
            float dx = a.X - b.X;
            float dz = a.Z - b.Z;

            return dx * dx + dz * dz;
        }
    }
}