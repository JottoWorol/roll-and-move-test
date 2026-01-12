using System;
using Cysharp.Threading.Tasks;
using Runtime.Interfaces;
using UnityEngine;

namespace Runtime
{
    /// <summary>
    ///     Relay between GameTurnsController and RollButtonView.
    ///     Single responsibility: Control roll button state and trigger rolls.
    ///     Works purely with interfaces - no direct UI logic.
    /// </summary>
    public class RollTrigger : IDisposable, IGameSystem
    {
        private readonly IGameTurnsController _gameTurnsController;
        private readonly IRollButtonController _rollButtonController;

        public RollTrigger(IRollButtonController rollButtonController, IGameTurnsController gameTurnsController)
        {
            _rollButtonController =
                rollButtonController ?? throw new ArgumentNullException(nameof(rollButtonController));
            _gameTurnsController = gameTurnsController ?? throw new ArgumentNullException(nameof(gameTurnsController));
        }

        public void Dispose()
        {
            if (_gameTurnsController != null)
            {
                _gameTurnsController.OnTurnStarted -= HandleTurnStarted;
                _gameTurnsController.OnTurnEnded -= HandleTurnEnded;
                _gameTurnsController.OnGameStarted -= HandleGameStarted;
            }

            if (_rollButtonController != null)
            {
                _rollButtonController.OnRollButtonClicked -= HandleRollButtonClick;
            }
        }

        public UniTask InitializeAsync()
        {
            _gameTurnsController.OnTurnStarted += HandleTurnStarted;
            _gameTurnsController.OnTurnEnded += HandleTurnEnded;
            _gameTurnsController.OnGameStarted += HandleGameStarted;
            _rollButtonController.OnRollButtonClicked += HandleRollButtonClick;
            Debug.Log("RollTrigger initialized successfully");
            return UniTask.CompletedTask;
        }

        private void HandleTurnStarted() => _rollButtonController.SetInteractable(false);

        private void HandleTurnEnded() => _rollButtonController.SetInteractable(true);

        private void HandleGameStarted() => _rollButtonController.SetInteractable(true);

        private async void HandleRollButtonClick()
        {
            if (!_gameTurnsController.IsTurnInProgress)
            {
                await _gameTurnsController.RollAndMovePlayerAsync();
            }
        }
    }
}
