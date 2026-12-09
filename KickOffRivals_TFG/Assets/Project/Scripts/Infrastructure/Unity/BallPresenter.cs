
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

        [Header("Fisicas del golpeo")]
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

            // Evita que la interpolacion muestre una
            // posicion anterior al soltar el balon.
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
            Vector3 position =
                _carrier.position +
                _carrier.forward * carryDistance +
                Vector3.up * ballHeight;

            transform.position = position;
        }

        public void Kick(BallKick kick, bool isShot)
        {
            Vector3 direction = new Vector3(
                kick.DirectionX,
                0f,
                kick.DirectionZ).normalized;

            // IMPORTANTE:
            // Calculamos el punto de salida actual
            // ANTES de liberar al jugador.
            Vector3 launchPosition = transform.position;

            if (_carrier != null)
            {
                launchPosition =
                    _carrier.position +
                    direction * carryDistance +
                    Vector3.up * ballHeight;
            }

            // Soltar la posesion visual.
            _carrier = null;

            // Colocar el Rigidbody exactamente
            // en el punto desde donde debe salir.
            _body.position = launchPosition;
            transform.position = launchPosition;

            // Sincronizar la posicion con las fisicas.
            Physics.SyncTransforms();

            // Reactivar la simulacion fisica.
            _body.isKinematic = false;
            _body.useGravity = true;

            _body.velocity = Vector3.zero;
            _body.angularVelocity = Vector3.zero;

            float lift = isShot ? shotLift : passLift;

            Vector3 desiredVelocity =
                direction * kick.Speed +
                Vector3.up * lift;

            // Aplicar el impulso del pase o disparo.
            _body.AddForce(
                desiredVelocity * _body.mass,
                ForceMode.Impulse);

            // Aplicar un poco de rotacion.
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

