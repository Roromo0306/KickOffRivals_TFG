using KickOffRivals.Domain.Models;
using UnityEngine.UIElements;

namespace KickOffRivals.AI.Domain
{
    public readonly struct BotDecision
    {
        public BotActionType Action { get; }
        public FieldPosition Target { get; }
        public int TargetPlayerId { get; }

        private BotDecision(BotActionType action, FieldPosition target, int targetPlayerId)
        {
            Action = action;
            Target = target;
            TargetPlayerId = targetPlayerId;
        }

        public static BotDecision Wait()
        {
            return new BotDecision(BotActionType.Wait, default, 0);
        }

        public static BotDecision MoveTo(FieldPosition target)
        {
            return new BotDecision(BotActionType.Move, target, 0);
        }

        public static BotDecision PassTo(FieldPosition target)
        {
            return new BotDecision(BotActionType.Pass, target, 0);
        }

        public static BotDecision ShootAt(FieldPosition target)
        {
            return new BotDecision(BotActionType.Shoot, target, 0);
        }

        public static BotDecision Tackle(int targetPlayerId, FieldPosition target)
        {
            return new BotDecision(BotActionType.Tackle, target, targetPlayerId);
        }

    }
}