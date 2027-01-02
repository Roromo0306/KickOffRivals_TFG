
using KickOffRivals.AI.Domain;

namespace KickOffRivals.AI.Application
{
    public interface IUtilitySelector
    {
        UtilityDecisionReport Select(BotContext context, BotTacticalState state, string previousOptionId);
    }
}
