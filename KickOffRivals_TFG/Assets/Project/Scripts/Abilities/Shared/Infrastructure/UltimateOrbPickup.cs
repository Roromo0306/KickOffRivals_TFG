
using UnityEngine;

namespace KickOffRivals.Infrastructure.Unity
{
    public sealed class UltimateOrbPickup : MonoBehaviour
    {
        [SerializeField, Min(0.1f)]
        private float pickupRadius = 0.9f;

        [Header("Respawn")]
        [SerializeField, Min(0.1f)] private float respawnSeconds = 15f;

        private float _respawnAt;
        private Renderer[] _renderers;

        private bool _collected;

        private void Awake()
        {
            _renderers = GetComponentsInChildren<Renderer>(true);
        }

        private void Update()
        {
            if(!_collected || Time.time < _respawnAt)
            {
                return;
            }

            //La orbe vuelve a estar disponible
            _collected = false;

            foreach(Renderer renderer in _renderers)
            {
                if (renderer != null)
                {
                    renderer.enabled = true;
                }
            }
        }

        public bool TryCollect(Vector3 playerPosition)
        {
            if (_collected || !gameObject.activeInHierarchy)
            {
                return false;
            }

            Vector3 center = playerPosition + Vector3.up * 0.4f;

            float distanceSquared = (transform.position - center).sqrMagnitude;

            if (distanceSquared > pickupRadius * pickupRadius)
            {
                return false;
            }

            _collected = true;
           _respawnAt = Time.time + respawnSeconds;

            foreach (Renderer renderer in _renderers)
            {
                if (renderer != null)
                {
                    renderer.enabled = false;
                }
            }

            return true;
        }
    }
}
