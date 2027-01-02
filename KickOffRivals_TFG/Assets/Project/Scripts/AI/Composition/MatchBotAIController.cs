using System.Collections.Generic;
using UnityEngine;
using KickOffRivals.AI.Application;
using KickOffRivals.AI.Domain;
using KickOffRivals.AI.Infrastructure;
using KickOffRivals.Application.FSM;
using KickOffRivals.Application.Services;
using KickOffRivals.Composition;
using KickOffRivals.Domain.Models;
using KickOffRivals.Infrastructure.Unity;

namespace KickOffRivals.AI.Composition
{
    public sealed class MatchBotAIController : MonoBehaviour
    {
        [Header("Configuracion")]
        [SerializeField] private BotAIConfig config;

        [Header("Gameplay")]
        [SerializeField] private MatchBallController ballController;
        [SerializeField] private Transform ballTransform;

        [Header("Referencias tacticas")]
        [SerializeField] private Transform homeGoalMarker;
        [SerializeField] private Transform awayGoalMarker;

        private sealed class RuntimeBot
        {
            public int PlayerId;
            public TeamSide Side;
            public int TeamIndex;

            public BotBrain Brain;
            public BotMovementView Movement;

            public BotDecision Decision;
            public float NextActionAt;

            public BotAiMetrics Metrics;

        }

        private readonly Dictionary<int, RuntimeBot> _bots = new Dictionary<int, RuntimeBot>();

        private IMatchService _matchService;
        private MatchSceneInstaller _installer;
        private MatchPhaseMachine _phase;
        private BotSettings _settings;

        private bool _initialized;
        private float _nextDecisionAt;

        private int? _lastObservedBallOwnerId;
        private bool _hasObservedBallOwner;

        private UtilityBotPolicy _utilityPolicy;
        private float _nextUtilityLogAt;

        // Guardamos posiciones anteriores para calcular velocidades aproximadas de los futbolistas.
        private readonly Dictionary<int, FieldPosition> _previousPositions = new Dictionary<int, FieldPosition>();

        private float _previousSnapshotTime = -1f;


        public bool Initialize(IMatchService matchService, MatchSceneInstaller installer)
        {
            if (_initialized)
            {
                return true;
            }

            if (config == null ||
                ballController == null ||
                ballTransform == null ||
                homeGoalMarker == null ||
                awayGoalMarker == null ||
                matchService?.CurrentMatch == null ||
                installer == null ||
                !installer.IsInitialized ||
                installer.PhaseMachine == null ||
                installer.Movement == null)
            {
                Debug.LogError("W08: faltan referencias del sistema de IA.");
                return false;
            }

            _matchService = matchService;
            _installer = installer;
            _phase = installer.PhaseMachine;

            _settings = config.CreateSettings();

            IBotPolicy policy;

            if (config.UseUtilityAI)
            {
                _utilityPolicy = new UtilityBotPolicy(new WeightedUtilitySelector(_settings, config.CreateUtilitySettings()));

                policy = _utilityPolicy;
            }
            else
            {
                _utilityPolicy = null;
                policy = new BasicBotPolicy(_settings);
            }

            var coordinator = new BotTeamCoordinator();

            MatchModel match = _matchService.CurrentMatch;

            if (!RegisterTeam(match.Home.Players, policy, coordinator))
            {
                return false;
            }

            if (!RegisterTeam(match.Away.Players, policy, coordinator))
            {
                return false;
            }

            ballController.ConfigureBotActions(matchService, _settings.TackleRange, _settings.TackleCooldown);

            _nextDecisionAt = 0f;
            _initialized = true;

            Debug.Log("W08: IA preparada. Un humano y cinco bots.");

            return true;
        }

        private bool RegisterTeam(IReadOnlyList<PlayerModel> players, IBotPolicy policy, BotTeamCoordinator coordinator)
        {
            for (int i = 0; i < players.Count; i++)
            {
                PlayerModel player = players[i];

                if (!_installer.Actors.TryGetValue(player.Id, out PlayerMotor actor))
                {
                    Debug.LogError($"W08: falta el actor {player.Id}.");
                    return false;
                }

                BotMovementView movement = actor.GetComponent<BotMovementView>();

                if (movement == null)
                {
                    movement = actor.gameObject.AddComponent<BotMovementView>();
                }

                movement.Initialize(_installer.Movement);

                _bots[player.Id] = new RuntimeBot
                {
                    PlayerId = player.Id,
                    Side = player.Side,
                    TeamIndex = i,
                    Brain = new BotBrain(policy, coordinator),
                    Movement = movement,
                    Decision = BotDecision.Wait(),
                    NextActionAt = 0f,
                    Metrics = new BotAiMetrics()
                };
            }

            return true;
        }

        private void Update()
        {
            if (!_initialized || _matchService.CurrentMatch == null || _phase.Current != MatchPhase.Playing)
            {
                return;
            }


            float now = Time.time;

            int? currentOwnerId = _matchService.CurrentMatch.Ball.OwnerPlayerId;

            bool possessionChanged = !_hasObservedBallOwner || currentOwnerId != _lastObservedBallOwnerId;

            // Recalcular inmediatamente si cambia la posesion o termina el intervalo.
            if (possessionChanged || now >= _nextDecisionAt)
            {
                EvaluateBots();

                float interval = currentOwnerId.HasValue ? _settings.DecisionInterval : config.FreeBallDecisionInterval;

                _nextDecisionAt = now + interval;
            }

            _lastObservedBallOwnerId = currentOwnerId;
            _hasObservedBallOwner = true;


            foreach (RuntimeBot bot in _bots.Values)
            {
                // El futbolista seleccionado siempre queda bajo control humano.
                if (IsHumanControlled(bot))
                {
                    continue;
                }

                ExecuteDecision(bot, now);
            }
        }

        private bool IsHumanControlled(RuntimeBot bot)
        {
            return bot.Side == TeamSide.Home && bot.PlayerId == _installer.HumanPlayerId;
        }


        private void EvaluateBots()
        {
            MatchModel match = _matchService.CurrentMatch;

            var snapshots = new List<BotPlayerSnapshot>(6);

            if (!AddTeamSnapshots(match.Home.Players, snapshots) || !AddTeamSnapshots(match.Away.Players, snapshots))
            {
                return;
            }

            foreach (BotPlayerSnapshot snapshot in snapshots)
            {
                _previousPositions[snapshot.Id] = snapshot.Position;
            }

            _previousSnapshotTime = Time.time;

            int humanId = _installer.HumanPlayerId;

            Vector3 ballPosition = ballTransform.position;

            var ballFieldPosition = new FieldPosition(ballPosition.x, ballPosition.z);

            int? ownerId = match.Ball.OwnerPlayerId;

            // Si el balon tiene propietario, el punto tactico es la posicion del portador.
            if (ownerId.HasValue && TryFindSnapshot(snapshots, ownerId.Value, out BotPlayerSnapshot owner))
            {
                ballFieldPosition = owner.Position;
            }

            bool logUtility = _utilityPolicy != null && config.ShowUtilityScores && Time.time >= _nextUtilityLogAt;

            foreach (RuntimeBot bot in _bots.Values)
            {
                if (IsHumanControlled(bot))
                {
                    bot.Decision = BotDecision.Wait();
                    continue;
                }

                if (!TryFindSnapshot(snapshots, bot.PlayerId, out BotPlayerSnapshot self))
                {
                    continue;
                }

                bool home = bot.Side == TeamSide.Home;

                Transform ownGoal = home ? homeGoalMarker : awayGoalMarker;

                Transform opponentGoal = home ? awayGoalMarker : homeGoalMarker;


                var context = new BotContext(
                    self,
                    snapshots,
                    humanId,
                    bot.TeamIndex,
                    ownerId,
                    ballFieldPosition,
                    ToFieldPosition(ownGoal.position),
                    ToFieldPosition(opponentGoal.position),

                    // Puede ejecutar pase, tiro o tackle solo si ha terminado el intervalo de accion.
                    Time.time >= bot.NextActionAt,

                    // Disponibilidad individual del tackle.
                    ballController.IsBotTackleReady(bot.PlayerId, Time.time));

                bot.Decision = bot.Brain.Think(context);


                bot.Metrics.RecordDecision(bot.Decision.Action);

                if (logUtility && _utilityPolicy.TryGetReport(bot.PlayerId, out UtilityDecisionReport report))
                {
                    Debug.Log(report.ToDebugString());
                }

            }


            if (logUtility)
            {
                _nextUtilityLogAt = Time.time + config.UtilityLogInterval;
            }

        }

        private bool AddTeamSnapshots(IReadOnlyList<PlayerModel> players, List<BotPlayerSnapshot> output)
        {
            foreach (PlayerModel player in players)
            {
                if (!_installer.Actors.TryGetValue(player.Id, out PlayerMotor actor) || actor == null)
                {
                    return false;
                }


                FieldPosition currentPosition = ToFieldPosition(actor.transform.position);

                FieldPosition velocity = default;

                float elapsed = Time.time - _previousSnapshotTime;

                if (_previousSnapshotTime >= 0f && elapsed > 0.0001f && _previousPositions.TryGetValue(player.Id, out FieldPosition previousPosition))
                {
                    velocity = new FieldPosition((currentPosition.X - previousPosition.X) / elapsed, (currentPosition.Z - previousPosition.Z) / elapsed);
                }

                output.Add(new BotPlayerSnapshot(player.Id, player.Side, currentPosition, velocity));

            }

            return true;
        }

        private static bool TryFindSnapshot(IReadOnlyList<BotPlayerSnapshot> players, int playerId, out BotPlayerSnapshot result)
        {
            foreach (BotPlayerSnapshot player in players)
            {
                if (player.Id == playerId)
                {
                    result = player;
                    return true;
                }
            }

            result = default;
            return false;
        }

        private void ExecuteDecision(RuntimeBot bot, float now)
        {
            BotDecision decision = bot.Decision;

            if (decision.Action == BotActionType.Wait)
            {
                return;
            }

            if (decision.Action == BotActionType.Move)
            {
                bot.Movement.MoveToward(decision.Target, Time.deltaTime, _settings.StopDistance, _settings.TurningSpeed);

                DrawDebugLine(bot, decision.Target);
                return;
            }

            if (now < bot.NextActionAt)
            {
                return;
            }

            Transform actorTransform = bot.Movement.transform;

            Vector3 actorPosition = actorTransform.position;

            Vector3 aim = new Vector3(decision.Target.X - actorPosition.x, 0f, decision.Target.Z - actorPosition.z);

            bool success = false;

            switch (decision.Action)
            {
                case BotActionType.Pass:
                    if (aim.sqrMagnitude > 0.001f)
                    {
                        success = ballController.TryBotPass(bot.PlayerId, aim.normalized);
                    }
                    break;

                case BotActionType.Shoot:
                    if (aim.sqrMagnitude > 0.001f)
                    {
                        success = ballController.TryBotShoot(bot.PlayerId, aim.normalized);
                    }
                    break;


                case BotActionType.Tackle:
                    // Orientarse hacia el rival antes de la entrada.
                    if (aim.sqrMagnitude > 0.001f)
                    {
                        Quaternion targetRotation = Quaternion.LookRotation(aim.normalized, Vector3.up);

                        actorTransform.rotation = Quaternion.RotateTowards(actorTransform.rotation, targetRotation, _settings.TurningSpeed * Time.deltaTime);
                    }

                    success = ballController.TryBotTackle(bot.PlayerId, decision.TargetPlayerId);
                    break;

            }

            bot.Metrics.RecordAttempt(decision.Action, success);

            bot.NextActionAt = now + (success ? _settings.ActionInterval : _settings.DecisionInterval);
        }

        private void DrawDebugLine(RuntimeBot bot, FieldPosition target)
        {
            if (!config.ShowDebugLines)
            {
                return;
            }

            Vector3 from = bot.Movement.transform.position;

            Vector3 to = new Vector3(target.X, from.y, target.Z);

            Color lineColor = bot.Side == TeamSide.Home ? Color.cyan : Color.red;

            Debug.DrawLine(from, to, lineColor);
        }

        private static FieldPosition ToFieldPosition(Vector3 position)
        {
            return new FieldPosition(position.x, position.z);
        }

        private void OnDestroy()
        {
            foreach (RuntimeBot bot in _bots.Values)
            {
                if (bot.Metrics != null)
                {
                    Debug.Log("[W10 Metrics] " + bot.Metrics.CreateSummary(bot.PlayerId));
                }
            }

            _bots.Clear();
            _initialized = false;
        }
    }
}
