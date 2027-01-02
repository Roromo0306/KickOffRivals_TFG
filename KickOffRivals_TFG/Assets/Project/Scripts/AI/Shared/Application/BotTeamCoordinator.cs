using KickOffRivals.AI.Domain;
using KickOffRivals.Domain.Models;

namespace KickOffRivals.AI.Application
{
    public sealed class BotTeamCoordinator
    {
        public BotTacticalState ChooseState(BotContext context)
        {
            //Si el propio bot tiene el balon ataca
            if(context.BallOwnerId == context.Self.Id)
            {
                return BotTacticalState.Attack;
            }

            //Si lo tiene un compañero, busca apoyo
            if (context.TeamHasBall)
            {
                return BotTacticalState.Support;
            }

            //Si el balon es libre o rival, solo un bot del equipo persigue directamente
            int pursuerId = FindClosestAvailableBot(context);

            return pursuerId == context.Self.Id ? BotTacticalState.Recover : BotTacticalState.Defend;
        }

        private static int FindClosestAvailableBot(BotContext context)
        {
            int chosenId = 0;
            float bestDistance = float.MaxValue;

            foreach(var player in context.Players)
            {
                if(player.Side != context.Self.Side)
                {
                    continue;
                }

                //El futbolista controlado por el player, no recibe instrucciones de IA
                if (player.Id == context.HumanPlayerId)
                {
                    continue;
                }

                float distance = DistanceSquared(player.Position, context.BallPosition);

                if(distance < bestDistance || (distance == bestDistance && (chosenId == 0 || player.Id < chosenId)))
                {
                    bestDistance = distance;
                    chosenId = player.Id;
                }
            }

            return chosenId;
        }

        private static float DistanceSquared(FieldPosition a, FieldPosition b)
        {
            float dx = a.X - b.X;
            float dz = a.Z - b.Z;

            return dx * dx + dz * dz;
        }
    }
}