
using NUnit.Framework;
using KickOffRivals.Application.Services;
using KickOffRivals.Domain.Models;

namespace KickOffRivals.Tests.EditMode
{
    public sealed class BallGameplayTests
    {
        private MatchService _match;
        private BallService _ball;
        private BallActionService _actions;

        [SetUp]
        public void SetUp()
        {
            _match = new MatchService(
                new MatchRules(3, 180f));

            _match.StartMatch();

            _ball = new BallService(_match);

            _actions = new BallActionService(
                _match, _ball, 15f, 22f);
        }

        [Test]
        public void Pass_ReleasesTheBall()
        {
            Assert.IsTrue(_ball.TryTakePossession(1));

            bool success = _actions.TryPass(
                1, 2,
                new FieldPosition(-8f, -3f),
                new FieldPosition(-8f, 0f),
                out BallKick kick);

            Assert.IsTrue(success);
            Assert.IsTrue(_match.CurrentMatch.Ball.IsFree);
            Assert.Greater(kick.Speed, 0f);
        }

        [Test]
        public void Pass_CannotTargetOppositeTeam()
        {
            _ball.TryTakePossession(1);

            bool success = _actions.TryPass(
                1, 4,
                new FieldPosition(-8f, -3f),
                new FieldPosition(8f, -3f),
                out BallKick kick);

            Assert.IsFalse(success);
            Assert.AreEqual(
                1, _match.CurrentMatch.Ball.OwnerPlayerId);
        }

        [Test]
        public void Shoot_TowardsOppositeGoal()
        {
            _ball.TryTakePossession(1);

            bool success = _actions.TryShoot(
                1,
                new FieldPosition(-8f, 0f),
                out BallKick kick);

            Assert.IsTrue(success);
            Assert.Greater(kick.DirectionX, 0f);
            Assert.IsTrue(_match.CurrentMatch.Ball.IsFree);
        }

        [Test]
        public void LostPossession_RejectsShot()
        {
            _ball.TryTakePossession(1);
            _ball.ReleaseBall();

            Assert.IsFalse(_actions.TryShoot(
                1,
                new FieldPosition(-8f, 0f),
                out BallKick kick));
        }

        [Test]
        public void Goal_CannotCountTwiceBeforeReset()
        {
            Assert.IsTrue(
                _match.TryRegisterGoal(TeamSide.Home));

            Assert.IsFalse(
                _match.TryRegisterGoal(TeamSide.Home));

            Assert.AreEqual(
                1, _match.CurrentMatch.HomeGoals);
        }

        [Test]
        public void ThreeKickoffCycles_KeepCorrectScore()
        {
            for (int i = 0; i < 3; i++)
            {
                Assert.IsTrue(_ball.TryTakePossession(1));

                Assert.IsTrue(_actions.TryPass(
                    1, 2,
                    new FieldPosition(-8f, -3f),
                    new FieldPosition(-8f, 0f),
                    out BallKick pass));

                // Simulamos que el compañero recoge el pase.
                Assert.IsTrue(_ball.TryTakePossession(2));

                Assert.IsTrue(_actions.TryShoot(
                    2,
                    new FieldPosition(-8f, 0f),
                    out BallKick shot));

                Assert.IsTrue(
                    _match.TryRegisterGoal(TeamSide.Home));

                Assert.IsFalse(
                    _match.TryRegisterGoal(TeamSide.Home));

                _match.ResetAfterGoal();
            }

            Assert.AreEqual(
                3, _match.CurrentMatch.HomeGoals);

            Assert.AreEqual(
                0, _match.CurrentMatch.AwayGoals);

            Assert.IsTrue(_match.CurrentMatch.Ball.IsFree);
        }
    }
}
