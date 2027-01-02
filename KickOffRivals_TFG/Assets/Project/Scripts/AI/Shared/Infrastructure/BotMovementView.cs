using System;
using UnityEngine;
using KickOffRivals.Application.Services;
using KickOffRivals.Domain.Models;
using KickOffRivals.Infrastructure.Unity;

namespace KickOffRivals.AI.Infrastructure
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class BotMovementView : MonoBehaviour
    {
        private CharacterController _controller;
        private PlayerMotor _playerMotor;
        private MovementService _movement;

        public void Initialize(MovementService movement)
        {
            _movement = movement ?? throw new ArgumentNullException(nameof(movement));

            _controller = GetComponent<CharacterController>();
            _playerMotor = GetComponent<PlayerMotor>();
        }

        public void MoveToward(FieldPosition target,float deltaTime,float stopDistance, float turningSpeed)
        {
            if (_movement == null || _controller == null || !_controller.enabled || deltaTime <= 0f)
            {
                return;
            }

            Vector3 current = transform.position;

            Vector3 offset = new Vector3(target.X - current.x, 0f, target.Z - current.z);

            float distance = offset.magnitude;

            if (distance <= stopDistance)
            {
                return;
            }

            Vector3 direction = offset / distance;

            float abilityMultiplier = _playerMotor != null ? _playerMotor.AbilitySpeedMultiplier : 1f;

            FieldPosition next = _movement.CalculateNext(new FieldPosition(current.x, current.z), direction.x, direction.z, deltaTime, abilityMultiplier);

            Vector3 displacement = new Vector3(next.X - current.x, 0f, next.Z - current.z);

            // No sobrepasar el destino solicitado.
            float maximumTravel = distance - stopDistance;

            if (displacement.magnitude > maximumTravel)
            {
                displacement = direction * maximumTravel;
            }

            _controller.Move(displacement);

            Quaternion desiredRotation = Quaternion.LookRotation(direction, Vector3.up);

            transform.rotation = Quaternion.RotateTowards(transform.rotation, desiredRotation, turningSpeed * deltaTime);
        }
    }
}
