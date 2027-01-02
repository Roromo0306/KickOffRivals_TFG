
using System.Text;
using KickOffRivals.AI.Domain;

namespace KickOffRivals.AI.Application
{
    public sealed class BotAiMetrics
    {
        private readonly int[] _chosen = new int[5];
        private readonly int[] _attempts = new int[5];
        private readonly int[] _successes = new int[5];

        public void RecordDecision(BotActionType action)
        {
            _chosen[(int)action]++;
        }

        public void RecordAttempt(BotActionType action, bool succeeded)
        {
            _attempts[(int)action]++;

            if (succeeded)
            {
                _successes[(int)action]++;
            }
        }

        public int GetChosen(BotActionType action)
        {
            return _chosen[(int)action];
        }

        public int GetAttempts(BotActionType action)
        {
            return _attempts[(int)action];
        }

        public int GetSuccesses(BotActionType action)
        {
            return _successes[(int)action];
        }

        public string CreateSummary(int playerId)
        {
            var result = new StringBuilder();

            result.Append("Bot ");
            result.Append(playerId);

            for (int i = 0; i < _chosen.Length; i++)
            {
                var action = (BotActionType)i;

                result.Append(" | ");
                result.Append(action);
                result.Append(": elegidas=");
                result.Append(_chosen[i]);
                result.Append(", intentos=");
                result.Append(_attempts[i]);
                result.Append(", exitos=");
                result.Append(_successes[i]);
            }

            return result.ToString();
        }
    }
}

