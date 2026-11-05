using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using KickOffRivals.Application.FSM;
using KickOffRivals.Application.Services;
using KickOffRivals.Domain.Models;
using KickOffRivals.Infrastructure.Unity;
using KickOffRivals.Presentation.Views;

namespace KickOffRivals.Composition
{
    public sealed class MatchSceneInstaller : MonoBehaviour
    {
        [Header("Prefabs y referencias")]
        [SerializeField] private PlayerMotor playerPrefab;
        [SerializeField] private Transform actorsParent;
        [SerializeField] private VirtualJoystickView joystick;

        [Header("Puntos de aparicion")]
        [SerializeField] private Transform[] homeSpawnPoints = new Transform[3];
        [SerializeField] private Transform[] awaySpawnPoints = new Transform[3];

        [Header("Configuración del movimiento")]
        [SerializeField, Min(0.1f)] private float movementSpeed = 6f;
        [SerializeField, Min(1f)] private float fieldHalfWidth = 13f;
        [SerializeField, Min(1f)] private float fieldHalfDepth = 6f;

        [Header("Fases del partido")]
        [SerializeField, Min(0f)] private float introSeconds = 1f;

        [Header("Colores provisionales")]
        [SerializeField] private Color homeColor = new Color(0.15f, 0.55f, 1f);
        [SerializeField] private Color awayColor = new Color(1f, 0.35f, 0.25f);

        private MatchPhaseMachine _phaseMachine;
        private PlayerMotor _controlledPlayer;
        private bool _initialized;

        public void Initialize(IMatchService matchService)
        {
            if (_initialized)
            {
                return;
            }           

            if (matchService == null || matchService.CurrentMatch == null)
            {
                Debug.LogError("No existe un partido lógico activo.");
                
                return;
 
            }

            var match = matchService.CurrentMatch;

            if (playerPrefab == null || actorsParent == null || joystick == null || !ValidSpawns(homeSpawnPoints, match.Home.Players.Count) || !ValidSpawns(awaySpawnPoints, match.Away.Players.Count))
            {
                Debug.LogError("Revisa las referencias del MatchSceneInstaller.");
                return;
            }

            var bounds = new FieldBounds(fieldHalfWidth,fieldHalfDepth);

            var movementService = new MovementService(bounds,movementSpeed);

            _phaseMachine = new MatchPhaseMachine();
            _phaseMachine.StateChanged += OnPhaseChanged;

            SpawnTeam(match.Home.Players, homeSpawnPoints, true,movementService);

            SpawnTeam(match.Away.Players, awaySpawnPoints, false, movementService);

            _initialized = true;

            Debug.Log("Match FSM: Intro");
            StartCoroutine(StartPlayingAfterIntro());
        }

        private bool ValidSpawns(Transform[] spawnPoints, int expectedCount)
        {
            if(spawnPoints == null || spawnPoints.Length != expectedCount)
            {
                return false;
            }

            foreach(var point in spawnPoints)
            {
                if(point == null)
                {
                    return false;
                }
            }
            return true;
        }

        private void SpawnTeam(IReadOnlyList<PlayerModel> players, Transform[] spawnPoints, bool isHome, MovementService movementService)
        {
            for(int i = 0; i < players.Count; i++)
            {
                PlayerMotor actor = Instantiate(playerPrefab, spawnPoints[i].position, spawnPoints[i].rotation, actorsParent);
                actor.enabled = false;
                bool isControlled = isHome && i == 0;

                if (isControlled)
                {
                    _controlledPlayer = actor;
                    actor.Initialize(joystick, movementService);
                }

                Renderer actorRenderer = actor.GetComponentInChildren<Renderer>();

                if(actorRenderer != null)
                {
                    var properties = new MaterialPropertyBlock();

                    actorRenderer.GetPropertyBlock(properties);

                    properties.SetColor("_BaseColor", isHome ? homeColor : awayColor);
                    actorRenderer.SetPropertyBlock(properties);
                }
            }
        }

        private IEnumerator StartPlayingAfterIntro()
        {
            if (introSeconds > 0f)
            {
                yield return new WaitForSeconds(introSeconds);
            }
               

            if (_phaseMachine.TryChangeTo(MatchPhase.Playing) && _controlledPlayer != null)
            {
                _controlledPlayer.enabled = true;
            }
        }

        private void OnPhaseChanged(MatchPhase phase)
        {
            Debug.Log($"Match FSM: {phase}");
        }

        private void OnDestroy()
        {
            if (_phaseMachine == null)
            {
                return;

            }

            if (_phaseMachine.Current != MatchPhase.Finished)
            {
                _phaseMachine.TryChangeTo(MatchPhase.Finished);
            }
            _phaseMachine.StateChanged -= OnPhaseChanged;
        }
    }
}