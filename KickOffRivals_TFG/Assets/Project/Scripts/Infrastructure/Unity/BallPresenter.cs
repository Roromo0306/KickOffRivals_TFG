using UnityEngine;
using KickOffRivals.Application.Services;

namespace KickOffRivals.Infrastructure.Unity
{
    [RequireComponent(typeof(Rigidbody), typeof(SphereCollider))]
    public sealed class BallPresenter : MonoBehaviour
    {
        [SerializeField] private float carryDistance = 0.8f;
        [SerializeField] private float ballHeight = 0.35f;

        private Rigidbody _body;
        private Transform _carrier;

        public Collider BallCollider { get; private set; }

        private void Awake()
        {
            _body = GetComponent<Rigidbody>();
            BallCollider = GetComponent<SphereCollider>();
        }

        public void Follow(Transform carrier)
        {
            if (!_body.isKinematic)
            {
                _body.velocity = Vector3.zero;
                _body.angularVelocity = Vector3.zero;
            }

            _body.isKinematic = true;
            _carrier = carrier;
            UpdateCarriedPosition();
        }

        private void LateUpdate()
        {
            if(_carrier != null)
            {
                UpdateCarriedPosition();
            }
        }

        private void UpdateCarriedPosition()
        {
            transform.position = _carrier.position + _carrier.forward * carryDistance + Vector3.up * ballHeight;
        }

        public void Kick(BallKick kick)
        {
            _carrier = null;
            _body.isKinematic = false;
            _body.velocity = Vector3.zero;
            _body.angularVelocity = Vector3.zero;

            Vector3 direction = new Vector3(kick.DirectionX, 0f, kick.DirectionZ);

            _body.AddForce(direction * kick.Speed, ForceMode.VelocityChange);
        }

        public void StopBall()
        {
            _carrier = null;

            if (!_body.isKinematic)
            {
                _body.velocity = Vector3.zero;
                _body.angularVelocity = Vector3.zero;
            }
            _body.isKinematic = true;
        }

        public void ResetToCenter()
        {
            StopBall();

            transform.position = new Vector3(0f, ballHeight, 0f);

            _body.isKinematic = false;
        }
    }
}