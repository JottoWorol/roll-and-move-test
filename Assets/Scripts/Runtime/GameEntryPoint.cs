using Runtime.GameStates;
using Runtime.GameStates.Controllers;
using Runtime.GameStates.States;
using UnityEngine;
using VContainer.Unity;

namespace Runtime
{
    /// <summary>
    ///     Main entry point for the game application.
    ///     Initializes core controllers and transitions to the initial game state.
    /// </summary>
    public class GameEntryPoint : IInitializable
    {
        private readonly GameplayController _gameplayController;
        private readonly PreGameplayController _preGameplayController;
        private readonly PreGameplayState _preGameplayState;
        private readonly GameStateController _stateController;

        public GameEntryPoint(GameStateController stateController, PreGameplayState preGameplayState,
            PreGameplayController preGameplayController, GameplayController gameplayController)
        {
            _gameplayController = gameplayController;
            _preGameplayController = preGameplayController;
            _preGameplayState = preGameplayState;
            _stateController = stateController;
        }

        public void Initialize()
        {
            Application.targetFrameRate = 60; //cap fps
            _preGameplayController.Initialize();
            _gameplayController.Initialize();
            _stateController.ChangeState(_preGameplayState);
            Debug.Log("GameEntryPoint initialized - transitioning to PreGameplay state");
        }
    }
}
