using KickOffRivals.Domain.Models;
using System;

namespace KickOffRivals.Application.Services
{
    public sealed class BallService : IBallService
    {
        private readonly IMatchService _matchService;

        public BallService(IMatchService matchService)
        {
            _matchService = matchService ?? throw new ArgumentNullException(nameof(matchService));
        }

        public bool TryTakePossession(int playerId)
        {
            var match = _matchService.CurrentMatch;

            if(match == null || !match.ContainsPlayer(playerId) || !match.Ball.IsFree)
            {
                return false;
            }

            match.Ball.AssignOwner(playerId);

            return true;
        }

        public bool TryReleaseFrom(int playerId)
        {
            var match = _matchService.CurrentMatch;

            if(match == null || match.Ball.OwnerPlayerId != playerId)
            {
                return false;
            }

            match.Ball.Release();
            return true;
        }

        public bool TryStealPossesion(int attackerId, int victimId)
        {
            var match = _matchService.CurrentMatch;

            if(match == null || attackerId == victimId || match.Ball.OwnerPlayerId != victimId)
            {
                return false;
            }

            bool attackerHome = BelongsTo(match.Home, attackerId);
            bool attackerAway = BelongsTo(match.Away, attackerId);

            bool victimHome = BelongsTo(match.Home, victimId);
            bool victimAway = BelongsTo(match.Away, victimId);

            bool opposingTeams = (attackerHome && victimAway) || (attackerAway && victimHome);

            if (!opposingTeams)
            {
                return false;
            }

            return match.Ball.TryTransferOwner(victimId, attackerId);
        }

        public void ReleaseBall()
        {
            var match = _matchService.CurrentMatch;

            if(match != null)
            {
                match.Ball.Release();
            }
        }


        private static bool BelongsTo(TeamModel team,int playerId)
        {
            foreach (var player in team.Players)
            {
                if (player.Id == playerId)
                {
                    return true;
                }
            }

            return false;
        }

    }
}