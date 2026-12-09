
using NUnit.Framework;
using KickOffRivals.Application.Services;
using KickOffRivals.Domain.Models;

namespace KickOffRivals.Tests.EditMode
{
    public sealed class BallFacingTests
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
                _match, _ball, 13f, 21f);
        }

        [Test]
        public void Pass_UsesFacingDirection()
        {
            _ball.TryTakePossession(1);

            bool success = _actions.TryPass(
                1, 0f, -1f, out BallKick kick);

            Assert.IsTrue(success);
            Assert.AreEqual(0f, kick.DirectionX, 0.001f);
            Assert.AreEqual(-1f, kick.DirectionZ, 0.001f);
        }

        [Test]
        public void Shot_DoesNotAutoAimAtGoal()
        {
            _ball.TryTakePossession(1);

            bool success = _actions.TryShoot(
                1, 0f, 1f, out BallKick kick);

            Assert.IsTrue(success);
            Assert.AreEqual(0f, kick.DirectionX, 0.001f);
            Assert.AreEqual(1f, kick.DirectionZ, 0.001f);
        }

        [Test]
        public void InvalidFacing_DoesNotReleaseBall()
        {
            _ball.TryTakePossession(1);

            bool success = _actions.TryShoot(
                1, 0f, 0f, out BallKick kick);

            Assert.IsFalse(success);
            Assert.AreEqual(
                1, _match.CurrentMatch.Ball.OwnerPlayerId);
        }
    }
}

