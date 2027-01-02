using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using KickOffRivals.Application.FSM;
using KickOffRivals.Application.Services;
using KickOffRivals.Domain.Models;
using KickOffRivals.Infrastructure.Unity;
using KickOffRivals.AI.Application;


namespace KickOffRivals.Composition
{
    public sealed class MatchBallController : MonoBehaviour, IMatchActionService, IMatchActionReadModel
    {
        [Header("Balon y porterias")]
        [SerializeField] private BallPresenter ballPrefab;
        [SerializeField] private Transform ballParent;
        [SerializeField] private GoalTrigger leftGoalTrigger;
        [SerializeField] private GoalTrigger rightGoalTrigger;

        [Header("Camara de apuntado")]
        [SerializeField] private Camera gameplayCamera;

        [Header("Pase y disparo")]
        [SerializeField, Min(1f)] private float passSpeed = 13f;
        [SerializeField, Min(1f)] private float shotSpeed = 21f;

        [Header("Recogida")]
        [SerializeField, Min(0.1f)]
        private float pickupRadius = 1.25f;

        [SerializeField, Min(0.35f)]
        private float maxPickupHeight = 0.75f;

        [Header("Tackle - W05")]
        [SerializeField, Min(0.1f)]
        private float tackleRange = 1.35f;

        [SerializeField, Range(1f, 89f)]
        private float tackleHalfAngle = 55f;

        [SerializeField, Min(0.1f)]
        private float tackleCooldown = 2.2f;

        [SerializeField, Min(0.1f)]
        private float tackleDashDistance = 2.2f;

        [SerializeField, Min(0.05f)]
        private float tackleDashDuration = 0.20f;

        [Header("Reinicio")]
        [SerializeField, Min(0f)]
        private float goalResetSeconds = 1f;

        [Header("Solo pruebas")]
        [SerializeField]
        private bool startWithAwayPossessionForTesting;

        private IMatchService _matchService;
        private IBallService _ballService;
        private BallActionService _actions;
        private TackleService _tackles;
        private TackleRules _tackleRules;
        private FieldBounds _fieldBounds;
        private IMatchService _botMatchService;
        private BallService _botBallService;
        private BotTackleService _botTackleService;


        private MatchPhaseMachine _phase;
        private IReadOnlyDictionary<int, PlayerMotor> _actors;

        private Action<int> _selectPlayer;
        private Action _resetPlayers;

        private BallPresenter _ball;
        private bool _initialized;

        private int _controlledHomePlayerId;
        private bool _tackleRunning;

        private int _lastKicker;
        private float _pickupAllowedAt;
        private float _ignoreKickerUntil;

        private TackleFeedback _lastFeedback;
        private float _feedbackClearAt;
        private float _nextUiRefreshAt;
        private bool _hadCooldown;

        private IMatchAbilityBridge _abilityBridge;

        private int _pendingPasserId;
        private bool _pendingPassEmpowered;

        public event Action Changed;

        public bool ControlledPlayerHasBall
        {
            get
            {
                var match = _matchService?.CurrentMatch;

                return _initialized && match != null && match.Ball.OwnerPlayerId == _controlledHomePlayerId;
            }
        }

        public bool IsTackling => _tackleRunning;

        public float TackleCooldownRemaining => _tackles == null ? 0f : _tackles.GetCooldownRemaining(_controlledHomePlayerId, Time.time);

        public float TackleCooldownDuration => _tackleRules == null ? tackleCooldown : _tackleRules.CooldownSeconds;

        public TackleFeedback LastTackleFeedback => _lastFeedback;

        public int ControlledHomePlayerId => _controlledHomePlayerId;

        public void ConfigureAbilityBridge(IMatchAbilityBridge bridge)
        {
            _abilityBridge = bridge;
        }

        private void ClearPendingPass()
        {
            _pendingPasserId = 0;
            _pendingPassEmpowered = false;
        }

        public bool Initialize(
            IMatchService matchService,
            MatchPhaseMachine phase,
            IReadOnlyDictionary<int, PlayerMotor> actors,
            Action<int> selectPlayer,
            Action resetPlayers,
            FieldBounds fieldBounds)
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
                matchService?.CurrentMatch == null ||
                phase == null ||
                actors == null ||
                selectPlayer == null ||
                resetPlayers == null ||
                fieldBounds == null)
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
            _fieldBounds = fieldBounds;

            _controlledHomePlayerId =
                matchService.CurrentMatch.Home.Players[0].Id;

            // Un mismo BallService para todas las acciones.
            _ballService = new BallService(matchService);

            _actions = new BallActionService(
                matchService,
                _ballService,
                passSpeed,
                shotSpeed);

            _tackleRules = new TackleRules(
                tackleRange,
                tackleHalfAngle,
                tackleCooldown,
                tackleDashDistance,
                tackleDashDuration);

            _tackles = new TackleService(
                matchService,
                _ballService,
                _tackleRules);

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

            if (startWithAwayPossessionForTesting &&
                (UnityEngine.Application.isEditor || Debug.isDebugBuild))
            {
                GiveBallToFirstAwayForTesting();
            }

            NotifyChanged();
            return true;
        }

        private void Update()
        {
            if (!_initialized)
                return;

            RefreshStatusTimers();

            if (_phase.Current != MatchPhase.Playing)
                return;

            var match = _matchService.CurrentMatch;

            if (match == null || !match.Ball.IsFree)
                return;

            Vector3 ballPosition = _ball.transform.position;

            if (Mathf.Abs(ballPosition.x) > 16f || Mathf.Abs(ballPosition.z) > 9f || ballPosition.y < -2f)
            {
                _ball.ResetToCenter();

                _pickupAllowedAt = Time.time + 0.2f;
                _lastKicker = 0;

                NotifyChanged();
                return;
            }

            if (Time.time < _pickupAllowedAt ||
                !_ball.CanBeCollected(maxPickupHeight))
                return;

            int nearestId = 0;
            float bestDistance =
                pickupRadius * pickupRadius;

            // W05: ambos equipos pueden recoger el balon.
            FindNearestPlayer(
                match.Home.Players,
                ballPosition,
                ref nearestId,
                ref bestDistance);

            FindNearestPlayer(
                match.Away.Players,
                ballPosition,
                ref nearestId,
                ref bestDistance);

            if (nearestId == 0 ||
                !_ballService.TryTakePossession(nearestId))
                return;

            _ball.Follow(_actors[nearestId].transform);

            if (_pendingPasserId != 0)
            {
                _abilityBridge?.NotifyBallReceived(
                    _pendingPasserId,
                    nearestId,
                    _pendingPassEmpowered,
                    Time.time);

                ClearPendingPass();
            }


          

            _lastKicker = 0;
            NotifyChanged();
            ClearPendingPass();

            Debug.Log($"Posesion: jugador {nearestId}");
        }

        private void FindNearestPlayer(
            IReadOnlyList<PlayerModel> players,
            Vector3 ballPosition,
            ref int nearestId,
            ref float bestDistance)
        {
            foreach (var player in players)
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
        }

        private static bool IsHomePlayer(
            MatchModel match,
            int playerId)
        {
            foreach (var player in match.Home.Players)
            {
                if (player.Id == playerId)
                    return true;
            }

            return false;
        }

        // BOTON CONTEXTUAL: PASS o TACKLE.
        public bool TryPrimaryAction()
        {
            return ControlledPlayerHasBall
                ? TryPass()
                : TryTackle();
        }

        public bool TryPrimaryAction(
            float horizontal,
            float vertical)
        {
            return ControlledPlayerHasBall
                ? TryPass(horizontal, vertical)
                : TryTackle(horizontal, vertical);
        }

        // PASS normal.
        public bool TryPass()
        {
            if (!TryGetCarrier(out int owner, out PlayerMotor actor))
                return false;

            return ExecutePass(owner, actor.transform.forward);
        }

        // PASS apuntado.
        public bool TryPass(
            float aimHorizontal,
            float aimVertical)
        {
            if (!TryGetCarrier(
                out int owner,
                out PlayerMotor actor))
                return false;

            if (!TryConvertAimToWorld(
                aimHorizontal,
                aimVertical,
                out Vector3 direction))
                return false;

            return ExecutePass(owner, direction);
        }

        private bool ExecutePass(int owner, Vector3 direction)
        {
            direction.y = 0f;

            if (direction.sqrMagnitude < 0.0001f)
            {
                return false;
            }

            direction.Normalize();

            if (!_actions.TryPass(owner, direction.x, direction.z, out BallKick kick))
                return false;

            _ball.Kick(kick, false);

            float speedMultiplier = _abilityBridge?.ConsumePassMultiplier(owner, Time.time) ?? 1f;

            if (speedMultiplier > 1f)
            {
                kick = new BallKick(kick.DirectionX, kick.DirectionZ, kick.Speed * speedMultiplier);
            }

            _pendingPasserId = owner;
            _pendingPassEmpowered = speedMultiplier > 1f;


            LockKicker(owner, false);
            NotifyChanged();

            return true;
        }

        public bool TryBotShoot(
            int botId,
            Vector3 worldDirection)
        {
            if (!_initialized ||
                _botMatchService?.CurrentMatch == null ||
                _botMatchService.CurrentMatch.Ball.OwnerPlayerId != botId ||
                !_actors.ContainsKey(botId) ||
                worldDirection.sqrMagnitude < 0.0001f)
            {
                return false;
            }

            return ExecuteShoot(
                botId,
                worldDirection.normalized);
        }


        public bool TryBotTackle(
            int attackerId,
            int victimId)
        {
            if (!_initialized ||
                _botMatchService?.CurrentMatch == null ||
                _botBallService == null ||
                _botTackleService == null ||
                attackerId == victimId)
            {
                return false;
            }

            MatchModel match =
                _botMatchService.CurrentMatch;

            // Solo se puede robar al propietario actual.
            if (match.Ball.OwnerPlayerId != victimId)
                return false;

            if (!_actors.TryGetValue(
                attackerId, out PlayerMotor attacker) ||
                !_actors.TryGetValue(
                victimId, out PlayerMotor victim))
            {
                return false;
            }

            // Los dos jugadores deben ser rivales.
            bool attackerIsHome = false;
            bool victimIsHome = false;

            foreach (PlayerModel player in match.Home.Players)
            {
                if (player.Id == attackerId)
                    attackerIsHome = true;

                if (player.Id == victimId)
                    victimIsHome = true;
            }

            if (attackerIsHome == victimIsHome)
                return false;

            Vector3 direction =
                victim.transform.position -
                attacker.transform.position;

            direction.y = 0f;

            float distance = direction.magnitude;

            if (distance < 0.001f)
                return false;

            // El rival debe estar delante del bot.
            float forwardDot = Vector3.Dot(
                attacker.transform.forward,
                direction / distance);

            if (forwardDot < 0.25f)
                return false;

            if (!_botTackleService.TryStart(
                attackerId,
                distance,
                Time.time))
            {
                return false;
            }

            if (!_botBallService.TryStealPossesion(
                attackerId,
                victimId))
            {
                return false;
            }

            // Sincronizar la representacion del balon
            // con el nuevo propietario.
            _ball.Follow(attacker.transform);

            _abilityBridge?.NotifySuccessfulTackle(
                attackerId,
                Time.time);

            NotifyChanged();

            return true;
        }


        public bool TryBotPass(
            int botId,
            Vector3 worldDirection)
        {
            if (!_initialized ||
                _botMatchService?.CurrentMatch == null ||
                _botMatchService.CurrentMatch.Ball.OwnerPlayerId != botId ||
                !_actors.ContainsKey(botId) ||
                worldDirection.sqrMagnitude < 0.0001f)
            {
                return false;
            }

            return ExecutePass(
                botId,
                worldDirection.normalized);
        }


        // SHOOT normal.
        public bool TryShoot()
        {
            if (!TryGetCarrier(out int owner, out PlayerMotor actor))
                return false;

            return ExecuteShoot(owner, actor.transform.forward);
        }

        // SHOOT apuntado.
        public bool TryShoot(
            float aimHorizontal,
            float aimVertical)
        {
            if (!TryGetCarrier(
                out int owner,
                out PlayerMotor actor))
                return false;

            if (!TryConvertAimToWorld(
                aimHorizontal,
                aimVertical,
                out Vector3 direction))
                return false;

            return ExecuteShoot(owner, direction);
        }

        private bool ExecuteShoot(
            int owner,
            Vector3 direction)
        {
            direction.y = 0f;

            if (direction.sqrMagnitude < 0.0001f)
                return false;

            direction.Normalize();

            if (!_actions.TryShoot(
                owner,
                direction.x,
                direction.z,
                out BallKick kick))
                return false;

            _ball.Kick(kick, true);
            LockKicker(owner, true);
            NotifyChanged();

            return true;
        }

        // TACKLE normal: sigue la mirada del jugador.
        public bool TryTackle()
        {
            if (!TryGetControlledPlayerForTackle(
                out int attackerId,
                out PlayerMotor actor))
                return false;

            return StartTackle(
                attackerId,
                actor,
                actor.transform.forward);
        }

        // TACKLE apuntado desde el boton.
        public bool TryTackle(
            float aimHorizontal,
            float aimVertical)
        {
            if (!TryGetControlledPlayerForTackle(
                out int attackerId,
                out PlayerMotor actor))
                return false;

            if (!TryConvertAimToWorld(
                aimHorizontal,
                aimVertical,
                out Vector3 direction))
                return false;

            return StartTackle(
                attackerId,
                actor,
                direction);
        }

        private bool TryGetControlledPlayerForTackle(
            out int attackerId,
            out PlayerMotor actor)
        {
            attackerId = _controlledHomePlayerId;
            actor = null;

            if (!_initialized ||
                _phase.Current != MatchPhase.Playing ||
                _tackleRunning ||
                ControlledPlayerHasBall)
                return false;

            return _actors.TryGetValue(
                attackerId,
                out actor);
        }

        private bool StartTackle(
            int attackerId,
            PlayerMotor actor,
            Vector3 direction)
        {
            direction.y = 0f;

            if (direction.sqrMagnitude < 0.0001f)
                return false;

            direction.Normalize();

            var dash =
                actor.GetComponent<TackleDashMotor>();

            if (dash == null)
            {
                Debug.LogError(
                    "Falta TackleDashMotor en PlayerPrototype.");
                return false;
            }

            if (!_tackles.TryStart(attackerId, Time.time))
            {
                SetFeedback(TackleFeedback.Cooldown);
                return false;
            }

            _tackleRunning = true;

            // Evita movimiento del joystick durante el tackle.
            actor.enabled = false;

            SetFeedback(TackleFeedback.Started);

            StartCoroutine(
                ExecuteTackle(
                    attackerId,
                    actor,
                    dash,
                    direction));

            return true;
        }

        private IEnumerator ExecuteTackle(
            int attackerId,
            PlayerMotor actor,
            TackleDashMotor dash,
            Vector3 direction)
        {
            bool success = false;

            yield return dash.Dash(
                direction,
                _tackleRules,
                _fieldBounds,
                () =>
                {
                    if (!TryHitOpponent(
                        attackerId,
                        actor,
                        direction))
                        return false;

                    success = true;
                    return true;
                });

            _tackles.Finish(attackerId);
            _tackleRunning = false;

            if (_phase.Current == MatchPhase.Playing)
            {
                _selectPlayer(_controlledHomePlayerId);

                if (!success)
                    SetFeedback(TackleFeedback.Miss);
            }

            NotifyChanged();
        }

        private bool TryHitOpponent(int attackerId, PlayerMotor attacker, Vector3 direction)
        {
            var match = _matchService.CurrentMatch;

            if (match == null || !match.Ball.OwnerPlayerId.HasValue)
                return false;

            int victimId = match.Ball.OwnerPlayerId.Value;

            if (!_actors.TryGetValue(victimId,out PlayerMotor victim))
                return false;

            Vector3 attackerPosition = attacker.transform.position;

            Vector3 victimPosition = victim.transform.position;

            bool stolen = _tackles.TrySteal(
                attackerId,
                victimId,
                new FieldPosition(
                    attackerPosition.x,
                    attackerPosition.z),
                new FieldPosition(
                    victimPosition.x,
                    victimPosition.z),
                direction.x,
                direction.z);

            _abilityBridge?.NotifySuccessfulTackle(attackerId, Time.time);

            if (!stolen)
                return false;

            _ball.Follow(attacker.transform);

            _lastKicker = 0;
            _pickupAllowedAt = Time.time + 0.1f;

            SetFeedback(TackleFeedback.Success);

            Debug.Log($"Tackle correcto: {attackerId} roba a {victimId}");

            return true;
        }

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

        private bool TryGetCarrier(
            out int owner,
            out PlayerMotor actor)
        {
            owner = 0;
            actor = null;

            if (_tackleRunning || !ControlledPlayerHasBall || //evitamos poder pasar o disparar si acabamos de robar el balon
                _phase.Current != MatchPhase.Playing)
                return false;

            owner = _controlledHomePlayerId;

            return _actors.TryGetValue(
                owner,
                out actor);
        }

        private void LockKicker(
            int ownerId,
            bool isShot)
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
            ClearPendingPass();
            NotifyChanged();

            return true;
        }

        private IEnumerator ResetAfterGoal()
        {
            yield return new WaitForSeconds(goalResetSeconds);

            _matchService.ResetAfterGoal();
            _resetPlayers();
            _ball.ResetToCenter();

            _controlledHomePlayerId =
                _matchService.CurrentMatch.Home.Players[0].Id;

            _lastKicker = 0;
            _pickupAllowedAt = Time.time + 0.2f;

            _phase.TryChangeTo(MatchPhase.Playing);

            NotifyChanged();
        }

        private void SetFeedback(TackleFeedback feedback)
        {
            _lastFeedback = feedback;
            _feedbackClearAt = Time.time + 1.1f;
            NotifyChanged();
        }

        private void RefreshStatusTimers()
        {
            if (_lastFeedback != TackleFeedback.None &&
                Time.time >= _feedbackClearAt)
            {
                _lastFeedback = TackleFeedback.None;
                NotifyChanged();
            }

            if (Time.time < _nextUiRefreshAt)
                return;

            _nextUiRefreshAt = Time.time + 0.1f;

            bool cooling =
                TackleCooldownRemaining > 0f;

            if (cooling || _hadCooldown)
                NotifyChanged();

            _hadCooldown = cooling;
        }

        private void NotifyChanged()
        {
            Changed?.Invoke();
        }

        // Solo para probar robos antes de implementar IA.
        private void GiveBallToFirstAwayForTesting()
        {
            if (!_initialized ||
                _tackleRunning ||
                _phase.Current == MatchPhase.Finished)
                return;

            var match = _matchService.CurrentMatch;

            if (match == null ||
                match.Away.Players.Count == 0)
                return;

            int rivalId = match.Away.Players[0].Id;

            if (!_actors.TryGetValue(
                rivalId,
                out PlayerMotor rival))
                return;

            _ballService.ReleaseBall();
            _ball.StopBall();

            if (!_ballService.TryTakePossession(rivalId))
                return;

            _ball.Follow(rival.transform);
            _lastKicker = 0;

            NotifyChanged();

            Debug.Log(
                $"Prueba W05: balon asignado a rival {rivalId}");
        }

        public void SetTackleCooldownMultiplier(float multiplier)
        {
            if (!_initialized || _tackles == null)
                return;

            _tackles.SetCooldownMultiplier(
                multiplier,
                UnityEngine.Time.time);

            NotifyChanged();
        }

        public void ConfigureBotActions(
            IMatchService matchService,
            float tackleRange,
            float tackleCooldown)
        {
            _botMatchService = matchService;

            // Utiliza el mismo modelo de partido.
            // No crea un segundo balon.
            _botBallService = new BallService(matchService);

            _botTackleService = new BotTackleService(
                tackleRange,
                tackleCooldown);
        }


        public void SetBotTackleCooldownMultiplier(
            float multiplier)
        {
            if (_botTackleService == null)
                return;

            _botTackleService.SetCooldownMultiplier(
                multiplier,
                Time.time);
        }


        public bool IsBotTackleReady(
            int playerId,
            float now)
        {
            return _botTackleService != null &&
                   _botTackleService.IsReady(playerId, now);
        }


#if UNITY_EDITOR
        [ContextMenu("W05 / Dar balon al primer rival")]
        private void DebugGiveBallToAway()
        {
            if (UnityEngine.Application.isPlaying)
                GiveBallToFirstAwayForTesting();
        }
#endif
    }
}
