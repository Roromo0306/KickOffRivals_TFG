
using UnityEngine;

namespace KickOffRivals.Infrastructure.Unity
{
    public sealed class UltimateOrbPickup : MonoBehaviour
    {
        [SerializeField, Min(0.1f)]
        private float pickupRadius = 0.9f;

        private bool _collected;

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
            gameObject.SetActive(false);

            return true;
        }
    }
}
