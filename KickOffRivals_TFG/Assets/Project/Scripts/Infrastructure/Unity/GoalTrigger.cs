using UnityEngine;
using KickOffRivals.Domain.Models;
using KickOffRivals.Composition;

namespace KickOffRivals.Infrastructure.Unity
{
    [RequireComponent(typeof(BoxCollider))]
    public sealed class GoalTrigger : MonoBehaviour
    {
        [SerializeField] private TeamSide scoringTeam;

        private MatchBallController _controller;
        private BallPresenter _ball;

        public void Bind(MatchBallController controller, BallPresenter ball)
        {
            _controller = controller;
            _ball = ball;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (_controller == null || _ball == null)
            {
                return;
            }

            var detected = other.GetComponentInParent<BallPresenter>();

            if(detected == _ball)
            {
                _controller.TryScoreGoal(scoringTeam);
            }

        }
    }
}