
using UnityEngine;
using KickOffRivals.Application.Services;
using KickOffRivals.Domain.Models;
using KickOffRivals.Presentation.ViewModels;
using KickOffRivals.Presentation.Views;

namespace KickOffRivals.Composition
{
    public sealed class MatchSessionController : MonoBehaviour
    {
        [Header("Configuracion y HUD")]
        [SerializeField] private MatchConfig matchConfig;
        [SerializeField] private MatchSessionView sessionView;

        [Header("Sistemas existentes")]
        [SerializeField] private MatchBallController ballController;

        [Header("Habilidades")]
        [SerializeField] private Character01AbilityController character01AbilityController;


        private MatchSessionService _session;
        private MatchSessionViewModel _viewModel;
        private MatchSceneInstaller _installer;

        private bool _initialized;
        private bool _pausedTimeScale;
        private bool _rushApplied;

        private float _timeScaleBeforePause = 1f;

        public bool Initialize(INavigationService navigation, MatchSceneInstaller installer)
        {
            if (_initialized)
                return true;

            if (matchConfig == null ||sessionView == null ||ballController == null ||installer == null || !installer.IsInitialized || installer.PhaseMachine == null || installer.Movement == null || navigation == null)
            {
                Debug.LogError("Referencias o inicializacion W06 incompletas.");
                return false;
            }

            _installer = installer;

            var clock = new MatchClock(matchConfig.DurationSeconds, matchConfig.FinalRushSeconds);

            Debug.Log(
                $"[W06] Config: {matchConfig.name} | " +
                $"Duracion: {matchConfig.DurationSeconds} | " +
                $"FinalRush: {matchConfig.FinalRushSeconds} | " +
                $"TimeScale: {Time.timeScale}");


            Debug.Log(
                $"[W06] Reloj creado con: " +
                $"{clock.RemainingSeconds} segundos");


            _session = new MatchSessionService(clock,installer.PhaseMachine,navigation);

            _viewModel = new MatchSessionViewModel(_session);

            sessionView.Bind(_viewModel);

            _session.Changed += ApplyGameState;

            _timeScaleBeforePause = Time.timeScale;
            _initialized = true;

            ApplyGameState();

            return true;
        }

        private void Update()
        {
            if (_initialized)
            {
                _session.Tick(Time.deltaTime);
            }
        }

        private void ApplyGameState()
        {
            if (!_initialized)
            {
                return;
            }

            if (_session.IsPaused && !_pausedTimeScale)
            {
                _timeScaleBeforePause = Time.timeScale;

                Time.timeScale = 0f;
                _pausedTimeScale = true;
            }
            else if (!_session.IsPaused && _pausedTimeScale)
            {
                Time.timeScale = _timeScaleBeforePause;
                _pausedTimeScale = false;
            }

            if (_rushApplied == _session.IsFinalRush)
                return;

            _rushApplied = _session.IsFinalRush;

            _installer.Movement.SetSpeedMultiplier(_rushApplied ? matchConfig.FinalRushSpeedMultiplier : 1f);

            ballController.SetTackleCooldownMultiplier(_rushApplied ? matchConfig.FinalRushCooldownMultiplier : 1f);


            ballController.SetBotTackleCooldownMultiplier(
                _rushApplied
                    ? matchConfig.FinalRushCooldownMultiplier
                    : 1f);


            if (character01AbilityController != null)
            {
                character01AbilityController.SetCooldownMultiplier(
                    _rushApplied
                        ? matchConfig.FinalRushCooldownMultiplier
                        : 1f);
            }

        }

        private void OnDestroy()
        {
            if (_pausedTimeScale)
            {
                Time.timeScale = _timeScaleBeforePause;
            }

            if (_session != null)
            {
                _session.Changed -= ApplyGameState;
            }             

            if (sessionView != null)
            {
                sessionView.Unbind();
            }              

            _viewModel?.Dispose();
            _session?.Dispose();
        }
    }
}
