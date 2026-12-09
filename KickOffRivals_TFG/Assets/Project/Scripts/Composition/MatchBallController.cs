
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using KickOffRivals.Application.FSM;
using KickOffRivals.Application.Services;
using KickOffRivals.Domain.Models;
using KickOffRivals.Infrastructure.Unity;

namespace KickOffRivals.Composition
{
    public sealed class MatchBallController :
        MonoBehaviour, IMatchActionService
    {
        [Header("Balon y porterias")]
        [SerializeField] private BallPresenter ballPrefab;
        [SerializeField] private Transform ballParent;
        [SerializeField] private GoalTrigger leftGoalTrigger;
        [SerializeField] private GoalTrigger rightGoalTrigger;

        [Header("Camara de apuntado")]
        [SerializeField] private Camera gameplayCamera;

        [Header("Potencia")]
        [SerializeField, Min(1f)] private float passSpeed = 13f;
        [SerializeField, Min(1f)] private float shotSpeed = 21f;

        [Header("Recogida")]
        [SerializeField, Min(0.1f)]
        private float pickupRadius = 1.25f;

        [SerializeField, Min(0.35f)]
        private float maxPickupHeight = 0.75f;

        [Header("Reinicio")]
        [SerializeField, Min(0f)]
        private float goalResetSeconds = 1f;

        private IMatchService _matchService;
        private IBallService _ballService;
        private BallActionService _actions;
        private MatchPhaseMachine _phase;

        private IReadOnlyDictionary<int, PlayerMotor> _actors;

        private Action<int> _selectPlayer;
        private Action _resetPlayers;

        private BallPresenter _ball;
        private bool _initialized;

        private float _pickupAllowedAt;
        private float _ignoreKickerUntil;
        private int _lastKicker;

        public bool Initialize(
            IMatchService matchService,
            MatchPhaseMachine phase,
            IReadOnlyDictionary<int, PlayerMotor> actors,
            Action<int> selectPlayer,
            Action resetPlayers)
        {
            if (_initialized)
                return true;

            if (gameplayCamera == null)
                gameplayCamera = Camera.main;

            if (ballPrefab == null ||
                ballParent == null ||
                leftGoalTrigger == null ||
                rightGoalTrigger == null ||
                gameplayCamera == null ||
                matchService == null ||
                phase == null ||
                actors == null ||
                selectPlayer == null ||
                resetPlayers == null)
            {
                Debug.LogError(
                    "Faltan referencias en MatchBallController.");
                return false;
            }

            _matchService = matchService;
            _phase = phase;
            _actors = actors;
            _selectPlayer = selectPlayer;
            _resetPlayers = resetPlayers;

            _ballService = new BallService(matchService);

            _actions = new BallActionService(
                matchService,
                _ballService,
                passSpeed,
                shotSpeed);

            _ball = Instantiate(
                ballPrefab,
                new Vector3(0f, 0.35f, 0f),
                Quaternion.identity,
                ballParent);

            _ball.ResetToCenter();

            foreach (var pair in _actors)
            {
                var controller =
                    pair.Value.GetComponent<CharacterController>();

                if (controller != null)
                {
                    Physics.IgnoreCollision(
                        _ball.BallCollider,
                        controller,
                        true);
                }
            }

            leftGoalTrigger.Bind(this, _ball);
            rightGoalTrigger.Bind(this, _ball);

            _initialized = true;
            return true;
        }

        private void Update()
        {
            if (!_initialized ||
                _phase.Current != MatchPhase.Playing)
                return;

            var match = _matchService.CurrentMatch;

            if (match == null || !match.Ball.IsFree)
                return;

            Vector3 ballPosition = _ball.transform.position;

            if (Mathf.Abs(ballPosition.x) > 16f ||
                Mathf.Abs(ballPosition.z) > 9f ||
                ballPosition.y < -2f)
            {
                _ball.ResetToCenter();
                _pickupAllowedAt = Time.time + 0.2f;
                _lastKicker = 0;
                return;
            }

            if (Time.time < _pickupAllowedAt)
                return;

            if (!_ball.CanBeCollected(maxPickupHeight))
                return;

            int nearestId = 0;
            float bestDistance = pickupRadius * pickupRadius;

            foreach (var player in match.Home.Players)
            {
                if (player.Id == _lastKicker &&
                    Time.time < _ignoreKickerUntil)
                    continue;

                if (!_actors.TryGetValue(
                    player.Id,
                    out PlayerMotor actor))
                    continue;

                Vector3 offset =
                    actor.transform.position - ballPosition;

                offset.y = 0f;

                float distance = offset.sqrMagnitude;

                if (distance <= bestDistance)
                {
                    bestDistance = distance;
                    nearestId = player.Id;
                }
            }

            if (nearestId == 0 ||
                !_ballService.TryTakePossession(nearestId))
                return;

            _ball.Follow(_actors[nearestId].transform);
            _selectPlayer(nearestId);
            _lastKicker = 0;

            Debug.Log($"Posesion: jugador {nearestId}");
        }

        // Pase normal: utiliza la mirada del jugador.
        public bool TryPass()
        {
            if (!TryGetCarrier(
                out int owner,
                out PlayerMotor actor))
                return false;

            Vector3 facing = actor.transform.forward;
            facing.y = 0f;

            return ExecutePass(owner, facing);
        }

        // Pase dirigido desde el boton arrastrable.
        public bool TryPass(float aimHorizontal, float aimVertical)
        {
            if (!TryGetCarrier(
                out int owner,
                out PlayerMotor actor))
                return false;

            if (!TryConvertAimToWorld(
                aimHorizontal,
                aimVertical,
                out Vector3 worldDirection))
                return false;

            return ExecutePass(owner, worldDirection);
        }

        private bool ExecutePass(int owner, Vector3 direction)
        {
            direction.y = 0f;

            if (direction.sqrMagnitude < 0.0001f)
                return false;

            direction.Normalize();

            if (!_actions.TryPass(
                owner,
                direction.x,
                direction.z,
                out BallKick kick))
                return false;

            _ball.Kick(kick, false);
            LockKicker(owner, false);

            return true;
        }

        // Convierte el gesto de pantalla a direccion XZ.
        private bool TryConvertAimToWorld(
            float horizontal,
            float vertical,
            out Vector3 direction)
        {
            direction = Vector3.zero;

            if (gameplayCamera == null ||
                float.IsNaN(horizontal) ||
                float.IsNaN(vertical) ||
                float.IsInfinity(horizontal) ||
                float.IsInfinity(vertical))
                return false;

            Vector3 right = Vector3.ProjectOnPlane(
                gameplayCamera.transform.right,
                Vector3.up);

            Vector3 up = Vector3.ProjectOnPlane(
                gameplayCamera.transform.up,
                Vector3.up);

            if (right.sqrMagnitude < 0.0001f ||
                up.sqrMagnitude < 0.0001f)
                return false;

            direction =
                right.normalized * horizontal +
                up.normalized * vertical;

            if (direction.sqrMagnitude < 0.0001f)
                return false;

            direction.Normalize();
            return true;
        }

        // El disparo mantiene el comportamiento anterior.

        

        private bool TryGetCarrier(
            out int owner,
            out PlayerMotor actor)
        {
            owner = 0;
            actor = null;

            var match = _matchService?.CurrentMatch;

            if (!_initialized ||
                _phase.Current != MatchPhase.Playing ||
                match == null ||
                !match.Ball.OwnerPlayerId.HasValue)
                return false;

            owner = match.Ball.OwnerPlayerId.Value;

            bool isHome = false;

            foreach (var player in match.Home.Players)
            {
                if (player.Id == owner)
                {
                    isHome = true;
                    break;
                }
            }

            return isHome &&
                   _actors.TryGetValue(owner, out actor);
        }

        // Disparo normal: hacia donde mira el jugador.
        public bool TryShoot()
        {
            if (!TryGetCarrier(
                out int owner,
                out PlayerMotor actor))
            {
                return false;
            }

            Vector3 facing = actor.transform.forward;
            facing.y = 0f;

            if (facing.sqrMagnitude < 0.0001f)
                return false;

            facing.Normalize();

            if (!_actions.TryShoot(
                owner,
                facing.x,
                facing.z,
                out BallKick kick))
            {
                return false;
            }

            _ball.Kick(kick, true);
            LockKicker(owner, true);

            return true;
        }

        // Disparo dirigido: hacia donde arrastramos SHOOT.
        public bool TryShoot(
            float aimHorizontal,
            float aimVertical)
        {
            if (!TryGetCarrier(
                out int owner,
                out PlayerMotor actor))
            {
                return false;
            }

            if (!TryConvertAimToWorld(
                aimHorizontal,
                aimVertical,
                out Vector3 worldDirection))
            {
                return false;
            }

            if (!_actions.TryShoot(
                owner,
                worldDirection.x,
                worldDirection.z,
                out BallKick kick))
            {
                return false;
            }

            _ball.Kick(kick, true);
            LockKicker(owner, true);

            return true;
        }

        private void LockKicker(int ownerId, bool isShot)
        {
            _lastKicker = ownerId;
            _ignoreKickerUntil = Time.time + 0.8f;

            _pickupAllowedAt =
                Time.time + (isShot ? 0.5f : 0.2f);
        }

        public bool TryScoreGoal(TeamSide scoringTeam)
        {
            if (!_initialized ||
                _phase.Current != MatchPhase.Playing)
                return false;

            var match = _matchService.CurrentMatch;

            if (match == null || !match.Ball.IsFree)
                return false;

            if (!_matchService.TryRegisterGoal(scoringTeam))
                return false;

            _phase.TryChangeTo(MatchPhase.GoalReset);
            _ball.StopBall();

            StartCoroutine(ResetAfterGoal());
            return true;
        }

        private IEnumerator ResetAfterGoal()
        {
            yield return new WaitForSeconds(goalResetSeconds);

            _matchService.ResetAfterGoal();
            _resetPlayers();
            _ball.ResetToCenter();

            _lastKicker = 0;
            _pickupAllowedAt = Time.time + 0.2f;

            _phase.TryChangeTo(MatchPhase.Playing);
        }
    }
}
