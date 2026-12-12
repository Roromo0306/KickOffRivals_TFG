
using System;
using System.Collections;
using UnityEngine;
using KickOffRivals.Domain.Models;

namespace KickOffRivals.Infrastructure.Unity
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class TackleDashMotor : MonoBehaviour
    {
        private CharacterController _controller;

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();
        }

        public IEnumerator Dash(Vector3 direction, TackleRules rules, FieldBounds bounds, Func<bool> tryHit)
        {
            if (_controller == null ||rules == null || bounds == null)
            {
                yield break;
            }

            direction.y = 0f;

            if (direction.sqrMagnitude < 0.0001f)
            {
                yield break;
            }

            direction.Normalize();

       
            transform.rotation = Quaternion.LookRotation(direction, Vector3.up);

            float elapsed = 0f;
            bool stealProcessed = false;

            while (elapsed < rules.DashDuration)
            {
                float dt = Mathf.Min(Time.deltaTime, rules.DashDuration - elapsed);

                if (dt <= 0f)
                {
                    yield return null;
                    continue;
                }

                float step = rules.DashDistance * (dt / rules.DashDuration);

                Vector3 desiredPosition = transform.position + direction * step;

                FieldPosition clamped = bounds.Clamp(new FieldPosition(desiredPosition.x, desiredPosition.z));

                Vector3 movement = new Vector3(clamped.X - transform.position.x, 0f, clamped.Z - transform.position.z);

                _controller.Move(movement);

                if (tryHit != null && tryHit())
                {
                    stealProcessed = tryHit();
                }

                elapsed += dt;
                yield return null;
            }
        }
    }
}
