using System;
using UnityEngine;
using KickOffRivals.Application.Ports;
using KickOffRivals.Application.Services;
using KickOffRivals.Domain.Models;

namespace KickOffRivals.Infrastructure.Unity
{
    [RequireComponent(typeof(CharacterController))]

    public sealed class PlayerMotor : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float rotationSpeed = 12f;

        private CharacterController _controller;
        private IInputReader _input;
        private MovementService _movementService;
        private float _abilitySpeedMultiplier = 1f;
        public float AbilitySpeedMultiplier => _abilitySpeedMultiplier;


        private void Awake()
        {
            _controller = GetComponent<CharacterController>();
        }
        public void Initialize(IInputReader input, MovementService movementService)
        {
            _input = input ?? throw new ArgumentNullException(nameof(input));
            _movementService = movementService ?? throw new ArgumentNullException(nameof(movementService));
            
            if(_controller == null)
            {
                _controller = GetComponent<CharacterController>();
            }
        }

        private void Update()
        {
            if(_input == null || _movementService == null)
            {
                return;
            }

            Vector3 position = transform.position;

            var current = new FieldPosition(position.x, position.z);

            FieldPosition next = _movementService.CalculateNext(current, _input.Horizontal, _input.Vertical, Time.deltaTime, _abilitySpeedMultiplier);

            Vector3 displacement = new Vector3(next.X - current.X, 0f, next.Z - current.Z);

            if(displacement.sqrMagnitude <= 0.000001)
            {
                return;
            }

            _controller.Move(displacement);

            Quaternion targetRotation = Quaternion.LookRotation(displacement.normalized, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Mathf.Clamp01(rotationSpeed * Time.deltaTime));

        }

        public void SetAbilitySpeedMultiplier(float multiplier)
        {
            if(multiplier <= 0f || float.IsNaN(multiplier) || float.IsInfinity(multiplier))
            {
                throw new ArgumentOutOfRangeException(nameof(multiplier));
            }

            _abilitySpeedMultiplier = multiplier;
        }
    }
}