
using UnityEngine;
using KickOffRivals.Application.Services;

namespace KickOffRivals.Infrastructure.Unity
{
    [RequireComponent(typeof(Rigidbody))]
    [RequireComponent(typeof(SphereCollider))]
    public sealed class BallPresenter : MonoBehaviour
    {
        [Header("Posesion")]
        [SerializeField] private float carryDistance = 0.8f;
        [SerializeField] private float ballHeight = 0.35f;

        [Header("Fisicas")]
        [SerializeField, Min(0f)]
        private float passLift = 1.6f;

        [SerializeField, Min(0f)]
        private float shotLift = 3f;

        [SerializeField, Min(0f)]
        private float rollSpinFactor = 0.3f;

        private Rigidbody _body;
        private Transform _carrier;

        public Collider BallCollider { get; private set; }

        private void Awake()
        {
            _body = GetComponent<Rigidbody>();
            BallCollider = GetComponent<SphereCollider>();

            _body.interpolation = RigidbodyInterpolation.None;
        }

        public void Follow(Transform carrier)
        {
            if (carrier == null)
                return;

            if (!_body.isKinematic)
            {
                _body.velocity = Vector3.zero;
                _body.angularVelocity = Vector3.zero;
            }

            _body.isKinematic = true;
            _body.useGravity = false;
            _carrier = carrier;

            UpdateCarriedPosition();
        }

        private void LateUpdate()
        {
            if (_carrier != null)
                UpdateCarriedPosition();
        }

        private void UpdateCarriedPosition()
        {
            transform.position =
                _carrier.position +
                _carrier.forward * carryDistance +
                Vector3.up * ballHeight;
        }

        public void Kick(BallKick kick, bool isShot)
        {
            Vector3 direction = new Vector3(
                kick.DirectionX,
                0f,
                kick.DirectionZ).normalized;

            // El punto de salida depende de donde esta
            // el balon, NO de la nueva direccion apuntada.
            Vector3 launchPosition = transform.position;

            if (_carrier != null)
            {
                launchPosition =
                    _carrier.position +
                    _carrier.forward * carryDistance +
                    Vector3.up * ballHeight;
            }

            _carrier = null;

            _body.position = launchPosition;
            transform.position = launchPosition;

            Physics.SyncTransforms();

            _body.isKinematic = false;
            _body.useGravity = true;

            _body.velocity = Vector3.zero;
            _body.angularVelocity = Vector3.zero;

            float lift = isShot ? shotLift : passLift;

            Vector3 velocity =
                direction * kick.Speed +
                Vector3.up * lift;

            _body.AddForce(
                velocity * _body.mass,
                ForceMode.Impulse);

            Vector3 rollAxis =
                Vector3.Cross(Vector3.up, direction);

            _body.AddTorque(
                rollAxis * kick.Speed * rollSpinFactor,
                ForceMode.VelocityChange);
        }

        public bool CanBeCollected(float maxHeight)
        {
            return _body != null &&
                   !_body.isKinematic &&
                   transform.position.y <= maxHeight;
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
            _body.useGravity = false;
        }

        public void ResetToCenter()
        {
            StopBall();

            Vector3 center = new Vector3(
                0f,
                ballHeight,
                0f);

            _body.position = center;
            transform.position = center;
            transform.rotation = Quaternion.identity;

            Physics.SyncTransforms();

            _body.isKinematic = false;
            _body.useGravity = true;
            _body.WakeUp();
        }
    }
}
