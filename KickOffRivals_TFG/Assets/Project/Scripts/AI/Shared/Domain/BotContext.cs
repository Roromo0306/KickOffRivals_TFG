using System;
using System.Collections.Generic;
using KickOffRivals.Domain.Models;

namespace KickOffRivals.AI.Domain
{
    public readonly struct BotPlayerSnapshot
    {
        public int Id { get; }
        public TeamSide Side { get; }
        public FieldPosition Position { get; }

        public FieldPosition Velocity { get; }

        public BotPlayerSnapshot(int id, TeamSide side, FieldPosition position, FieldPosition velocity = default)
        {
            Id = id;
            Side = side;
            Position = position;
            Velocity = velocity;
        }

    }
    public sealed class BotContext
    {
        public BotPlayerSnapshot Self { get; }
        public IReadOnlyList<BotPlayerSnapshot> Players { get; }
        public int HumanPlayerId { get; }
        public int TeamIndex { get; }
        public int? BallOwnerId { get; }

        public FieldPosition BallPosition { get; }
        public FieldPosition OwnGoal { get; }
        public FieldPosition OpponentGoal { get; }
        public bool CanUseBallActions { get; }
        public bool CanTackle { get; }

        public BotContext(BotPlayerSnapshot self, IReadOnlyList<BotPlayerSnapshot> players, int humanPlayerId, int teamIndex, int? ballOwnerId, FieldPosition ballPosition, FieldPosition ownGoal, FieldPosition opponentGoal, bool canUseBallActions = true, bool canTackle = true)
        {
            Self = self;
            Players = players;
            HumanPlayerId = humanPlayerId;
            TeamIndex = teamIndex;
            BallOwnerId = ballOwnerId;
            BallPosition = ballPosition;
            OwnGoal = ownGoal;
            OpponentGoal = opponentGoal;
            CanUseBallActions = canUseBallActions;
            CanTackle = canTackle;
        }

        public bool TryGetPlayer(int playerId, out BotPlayerSnapshot player)
        {
            foreach (var candidate in Players)
            {
                if (candidate.Id == playerId)
                {
                    player = candidate;
                    return true;
                }
            }

            player = default;
            return false;
        }

        public bool TeamHasBall
        {
            get
            {
                if (!BallOwnerId.HasValue)
                {
                    return false;
                }

                return TryGetPlayer(BallOwnerId.Value, out BotPlayerSnapshot owner) && owner.Side == Self.Side;
            }
        }
    }
}
