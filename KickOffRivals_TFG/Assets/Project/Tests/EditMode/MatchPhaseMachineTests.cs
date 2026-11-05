
using NUnit.Framework;
using KickOffRivals.Application.FSM;

namespace KickOffRivals.Tests.EditMode
{
    public sealed class MatchPhaseMachineTests
    {
        [Test]
        public void MatchPhase_ValidTransitionsWork()
        {
            var fsm = new MatchPhaseMachine();

            Assert.AreEqual(MatchPhase.Intro, fsm.Current);

            Assert.IsTrue(fsm.TryChangeTo(MatchPhase.Playing));

            Assert.IsTrue(fsm.TryChangeTo(MatchPhase.GoalReset));

            Assert.IsTrue(fsm.TryChangeTo(MatchPhase.Playing));

            Assert.IsTrue(fsm.TryChangeTo(MatchPhase.Finished));
        }

        [Test]
        public void MatchPhase_InvalidTransitionIsRejected()
        {
            var fsm = new MatchPhaseMachine();

            Assert.IsFalse(fsm.TryChangeTo(MatchPhase.GoalReset));

            Assert.AreEqual(MatchPhase.Intro,fsm.Current);
        }
    }
}
