
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using KickOffRivals.Application.FSM;
using KickOffRivals.Application.Services;
using KickOffRivals.Domain.Models;
using KickOffRivals.Infrastructure.Unity;
using KickOffRivals.Presentation.Views;
using KickOffRivals.Presentation.ViewModels;

namespace KickOffRivals.Composition
{
    public sealed class MatchSceneInstaller : MonoBehaviour
    {
        [Header("Personajes")]
        [SerializeField] private PlayerMotor playerPrefab;
        [SerializeField] private Transform actorsParent;
        [SerializeField] private VirtualJoystickView joystick;

        [SerializeField] private Transform[] homeSpawnPoints = new Transform[3];

        [SerializeField] private Transform[] awaySpawnPoints = new Transform[3];

        [Header("Movimiento")]
        [SerializeField] private float movementSpeed = 6f;
        [SerializeField] private float fieldHalfWidth = 13f;
        [SerializeField] private float fieldHalfDepth = 6f;

        [Header("FSM")]
        [SerializeField] private float introSeconds = 1f;

        [Header("Colores")]
        [SerializeField]private Color homeColor = new Color(0.15f, 0.55f, 1f);

        [SerializeField]private Color awayColor = new Color(1f, 0.35f, 0.25f);

        [Header("W04 - Balon y acciones")]
        [SerializeField] private MatchBallController ballController;
        [SerializeField] private MatchActionsView matchActionsView;

        private readonly Dictionary<int, PlayerMotor> _actors = new Dictionary<int, PlayerMotor>();

        private readonly Dictionary<int, Transform> _spawns = new Dictionary<int, Transform>();

        private MatchPhaseMachine _phaseMachine;
        private MovementService _movement;

        private int _controlledPlayerId;
        private bool _initialized;

        // W06: acceso a los sistemas existentes.
        public bool IsInitialized => _initialized;
        public MatchPhaseMachine PhaseMachine => _phaseMachine;
        public MovementService Movement => _movement;
        public int HumanPlayerId => _controlledPlayerId;

        public IReadOnlyDictionary<int, PlayerMotor> Actors => _actors;


        public void Initialize(IMatchService matchService)
        {
            if (_initialized)
                return;

            if (matchService?.CurrentMatch == null ||
                playerPrefab == null ||
                actorsParent == null ||
                joystick == null ||
                ballController == null ||
                matchActionsView == null ||
                !ValidSpawns(homeSpawnPoints, 3) ||
                !ValidSpawns(awaySpawnPoints, 3))
            {
                Debug.LogError(
                    "Revisa las referencias de MatchSceneInstaller.");
                return;
            }

            var match = matchService.CurrentMatch;

            var bounds = new FieldBounds(
                fieldHalfWidth,
                fieldHalfDepth);

            _movement = new MovementService(
                bounds,
                movementSpeed);

            _phaseMachine = new MatchPhaseMachine();
            _phaseMachine.StateChanged += OnPhaseChanged;

            SpawnTeam(
                match.Home.Players,
                homeSpawnPoints,
                true,
                _movement);

            SpawnTeam(
                match.Away.Players,
                awaySpawnPoints,
                false,
                _movement);

            _controlledPlayerId = match.Home.Players[0].Id;

            if (!ballController.Initialize(
                matchService,
                _phaseMachine,
                _actors,
                SelectControlledPlayer,
                ResetPlayersToKickoff,
                bounds))
            {
                return;
            }

            var actionsViewModel =
                new MatchActionsViewModel(
                    ballController,
                    ballController);

            matchActionsView.Bind(actionsViewModel);

            _initialized = true;

            Debug.Log("Match FSM: Intro");

            StartCoroutine(StartPlayingAfterIntro());
        }

        private bool ValidSpawns(
            Transform[] points,
            int count)
        {
            if (points == null || points.Length != count)
                return false;

            foreach (var point in points)
            {
                if (point == null)
                    return false;
            }

            return true;
        }

        private void SpawnTeam(
            IReadOnlyList<PlayerModel> players,
            Transform[] spawnPoints,
            bool isHome,
            MovementService movement)
        {
            for (int i = 0; i < players.Count; i++)
            {
                PlayerMotor actor = Instantiate(
                    playerPrefab,
                    spawnPoints[i].position,
                    spawnPoints[i].rotation,
                    actorsParent);

                int id = players[i].Id;

                actor.name =
                    $"{players[i].Side}_Player_{id}";

                actor.enabled = false;

                if (isHome)
                    actor.Initialize(joystick, movement);

                _actors.Add(id, actor);
                _spawns.Add(id, spawnPoints[i]);

                Renderer renderer =
                    actor.GetComponentInChildren<Renderer>();

                if (renderer != null)
                {
                    var block = new MaterialPropertyBlock();

                    renderer.GetPropertyBlock(block);

                    block.SetColor(
                        "_BaseColor",
                        isHome ? homeColor : awayColor);

                    renderer.SetPropertyBlock(block);
                }
            }
        }


        private void SelectControlledPlayer(int playerId)
        {
            // El control humano se fija al comenzar el partido.
            // Una nueva posesion no cambia al jugador controlado.
            foreach (var pair in _actors)
            {
                pair.Value.enabled =
                    pair.Key == _controlledPlayerId &&
                    _phaseMachine.Current == MatchPhase.Playing &&
                    !ballController.IsTackling;
            }
        }


        private void ResetPlayersToKickoff()
        {
            foreach (var pair in _actors)
            {
                PlayerMotor motor = pair.Value;
                Transform spawn = _spawns[pair.Key];

                motor.enabled = false;

                var controller =
                    motor.GetComponent<CharacterController>();

                controller.enabled = false;

                motor.transform.SetPositionAndRotation(
                    spawn.position,
                    spawn.rotation);

                controller.enabled = true;
            }

        }

        private IEnumerator StartPlayingAfterIntro()
        {
            if (introSeconds > 0f)
                yield return new WaitForSeconds(introSeconds);

            _phaseMachine.TryChangeTo(
                MatchPhase.Playing);
        }

        private void OnPhaseChanged(MatchPhase phase)
        {
            Debug.Log($"Match FSM: {phase}");

            foreach (var pair in _actors)
            {
                pair.Value.enabled =
                    phase == MatchPhase.Playing &&
                    pair.Key == _controlledPlayerId &&
                    !ballController.IsTackling;
            }
        }

        private void OnDestroy()
        {
            if (matchActionsView != null)
                matchActionsView.Unbind();

            if (_phaseMachine == null)
                return;

            if (_phaseMachine.Current != MatchPhase.Finished)
                _phaseMachine.TryChangeTo(
                    MatchPhase.Finished);

            _phaseMachine.StateChanged -= OnPhaseChanged;
        }
    }
}
