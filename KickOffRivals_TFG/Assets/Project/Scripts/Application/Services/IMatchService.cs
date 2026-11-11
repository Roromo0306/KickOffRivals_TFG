using KickOffRivals.Domain.Models;

namespace KickOffRivals.Application.Services
{
    public interface IMatchService
    {
        MatchModel CurrentMatch {  get; }
        MatchResult LastResult { get; }

        void StartMatch();
        void FinishMatch();

        bool TryRegisterGoal(TeamSide scoringTeam);
        void ResetAfterGoal();
    }
}