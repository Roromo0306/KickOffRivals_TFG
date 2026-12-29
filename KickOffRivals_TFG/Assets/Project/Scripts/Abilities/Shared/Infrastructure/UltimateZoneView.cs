
using UnityEngine;
using KickOffRivals.Domain.Models;

namespace KickOffRivals.Infrastructure.Unity
{
    public sealed class UltimateZoneView : MonoBehaviour
    {
        public void ShowAt(FieldPosition center, float radius)
        {
            transform.position = new Vector3(center.X, 0.06f, center.Z);

            transform.localScale = new Vector3(radius * 2f, 0.04f, radius * 2f);

            gameObject.SetActive(true);
        }

        public void Hide()
        {
            if (gameObject.activeSelf)
            {
                gameObject.SetActive(false);
            }
        }
    }
}
