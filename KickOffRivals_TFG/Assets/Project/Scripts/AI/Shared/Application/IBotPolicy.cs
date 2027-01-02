using KickOffRivals.AI.Domain;

namespace KickOffRivals.AI.Application
{
    public interface IBotPolicy
    {
        BotDecision Decide(BotContext context, BotTacticalState state);
    }
}
