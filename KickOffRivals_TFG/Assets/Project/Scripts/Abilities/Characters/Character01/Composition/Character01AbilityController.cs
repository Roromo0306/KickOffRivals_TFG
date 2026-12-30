using System;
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
    public sealed class Character01AbilityController : MonoBehaviour,
        IMatchAbilityBridge,
        ICharacterAbilityPort
    {
        [Header("Configuracion")]
        [SerializeField] private Character01AbilityConfig config;

        [Header("Sistemas del partido")]
        [SerializeField] private MatchBallController ballController;

        [Header("Presentacion")]
        [SerializeField] private Character01AbilityView abilityView;

        [SerializeField] private UltimateZoneView zoneView;

        [SerializeField] private UltimateOrbPickup[] orbs;

        private IMatchService _match;
        private MatchPhaseMachine _phase;

        private IReadOnlyDictionary<int, PlayerMotor> _actors;

        private Character01AbilityKit _kit;
        private Character01AbilityViewModel _viewModel;

        private int _characterId;
        private bool _initialized;
        private float _nextUiRefresh;

        public event Action Changed;

        public bool IsCharacterSelected => _initialized && ballController.ControlledHomePlayerId == _characterId;

        private bool CharacterHasBall => _match?.CurrentMatch != null && _match.CurrentMatch.Ball.OwnerPlayerId == _characterId;

        public bool IsNormalArmed => _initialized && _kit.IsNormalArmed;

        public float NormalCooldownRemaining => _initialized ? _kit.NormalCooldownRemaining(Time.time) : 0f;

        public bool CanActivateNormal => _initialized && _phase.Current == MatchPhase.Playing && IsCharacterSelected && _kit.CanActivateNormal(Time.time, CharacterHasBall);

        public bool CanActivateUltimate => _initialized && _phase.Current == MatchPhase.Playing && IsCharacterSelected && _kit.CanActivateUltimate(Time.time);

        public bool IsUltimateActive => _initialized && _kit.IsUltimateActive(Time.time);

        public float UltimateCharge01 => _initialized ? _kit.UltimateCharge01 : 0f;

        public bool Initialize(IMatchService match, MatchSceneInstaller installer)
        {
            if (_initialized)
            {
                return true;
            }

            if (config == null || ballController == null || abilityView == null || zoneView == null || match?.CurrentMatch == null || installer == null || !installer.IsInitialized || installer.PhaseMachine == null)
            {
                Debug.LogError( "Referencias incompletas de Character01.");
                return false;
            }

            _match = match;
            _phase = installer.PhaseMachine;
            _actors = installer.Actors;

            // W07: el primer jugador Home es Character01.
            _characterId = match.CurrentMatch.Home.Players[0].Id;

            if (!_actors.ContainsKey(_characterId))
            {
                Debug.LogError("No se encontro el actor Character01.");
                return false;
            }

            _kit = new Character01AbilityKit(_characterId, config.CreateSettings());

            _kit.Changed += OnKitChanged;

            _initialized = true;

            zoneView.Hide();

            // El balon solo conoce el contrato generico.
            ballController.ConfigureAbilityBridge(this);

            _viewModel = new Character01AbilityViewModel(this);

            abilityView.Bind(_viewModel);

            return true;
        }

        private void LateUpdate()
        {
            if (!_initialized || _match?.CurrentMatch == null)
            {
                return;
            }

            float now = Time.time;

            // Cancela el pase preparado cuando caduca o cuando el personaje pierde la posesion.
            _kit.Tick(now, CharacterHasBall);

            if (_phase.Current == MatchPhase.Playing)
            {
                CollectNearbyOrbs();
            }


            if (_kit.IsUltimateActive(now))
            {
                if (_actors.TryGetValue(_characterId,out PlayerMotor characterMotor) && characterMotor != null)
                {
                    Vector3 position = characterMotor.transform.position;

                    // Actualizamos el centro real del efecto.
                    _kit.UpdateUltimateCenter(now, new FieldPosition(position.x, position.z));

                    // Movemos el circulo visual al nuevo centro.
                    zoneView.ShowAt(_kit.UltimateCenter, _kit.UltimateRadius);
                }
            }
            else
            {
                zoneView.Hide();
            }


            // Aplicamos las mejoras solo al equipo Home.
            foreach (var player in _match.CurrentMatch.Home.Players)
            {
                if (!_actors.TryGetValue(player.Id, out PlayerMotor actor))
                {
                    continue;
                }

                Vector3 position = actor.transform.position;

                float multiplier = _kit.GetSpeedMultiplier(player.Id, new FieldPosition(position.x, position.z), now);

                actor.SetAbilitySpeedMultiplier(multiplier);
            }

            if (!IsUltimateActive)
            {
                zoneView.Hide();
            }

            // Actualizar los valores visibles del HUD.
            if (now >= _nextUiRefresh)
            {
                _nextUiRefresh = now + 0.1f;
                Changed?.Invoke();
            }
        }

        private void CollectNearbyOrbs()
        {
            if (orbs == null || _kit.UltimateCharge01 >= 1f)
            {
                return;
            }

            Vector3 characterPosition = _actors[_characterId].transform.position;

            foreach (var orb in orbs)
            {
                if (orb == null)
                {
                    continue;
                }

                if (orb.TryCollect(characterPosition))
                {
                    _kit.CollectOrb(_characterId);
                }
            }
        }

        public bool TryActivateNormal()
        {
            if (!CanActivateNormal)
            {
                return false;
            }

            return _kit.TryActivateNormal(Time.time, CharacterHasBall);
        }

        public bool TryActivateUltimate()
        {
            if (!CanActivateUltimate)
            {
                return false;
            }

            Vector3 position = _actors[_characterId].transform.position;

            var fieldPosition = new FieldPosition(position.x, position.z);

            if (!_kit.TryActivateUltimate(Time.time, fieldPosition))
            {
                return false;
            }

            zoneView.ShowAt(_kit.UltimateCenter, _kit.UltimateRadius);

            return true;
        }

        public float ConsumePassMultiplier(int passerId, float now)
        {
            return _initialized ? _kit.ConsumePassMultiplier(passerId, now) : 1f;
        }

        public void NotifyBallReceived(int passerId,int receiverId, bool wasEmpowered, float now)
        {
            if (!_initialized || _match.CurrentMatch == null)
            {
                return;
            }

            bool isTeammate = false;

            foreach (var player in _match.CurrentMatch.Home.Players)
            {
                if (player.Id == receiverId)
                {
                    isTeammate = true;
                    break;
                }
            }

            _kit.OnPassReceived(passerId, receiverId, isTeammate, wasEmpowered, now);
        }

        public void NotifySuccessfulTackle(int playerId, float now)
        {
            if (_initialized)
            {
                _kit.OnSuccessfulTackle(playerId);
            }
        }

        public void SetCooldownMultiplier(float multiplier)
        {
            if (!_initialized)
            {
                return;
            }

            _kit.SetCooldownMultiplier(multiplier, Time.time);
        }

        private void OnKitChanged()
        {
            Changed?.Invoke();
        }

        private void OnDestroy()
        {
            if (ballController != null)
            {
                ballController.ConfigureAbilityBridge(null);
            }

            if (_kit != null)
            {
                _kit.Changed -= OnKitChanged;
            }               

            if (abilityView != null)
            {
                abilityView.Unbind();
            }

            _viewModel?.Dispose();

            if (zoneView != null)
            {
                zoneView.Hide();
            }

            if (_match?.CurrentMatch != null && _actors != null)
            {
                foreach (var player in _match.CurrentMatch.Home.Players)
                {
                    if (_actors.TryGetValue(player.Id, out PlayerMotor actor) && actor != null)
                    {
                        actor.SetAbilitySpeedMultiplier(1f);
                    }
                }
            }

            _initialized = false;
        }
    }
}
