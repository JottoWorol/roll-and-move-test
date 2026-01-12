using System;
using Runtime.GameStates.States;
using UnityEngine;

namespace Runtime.GameStates
{
    /// <summary>
    ///     Controls game state transitions and manages the current game state.
    /// </summary>
    public class GameStateController
    {
        public GameStateBase CurrentState { get; private set; }
        public event Action<StateChangeData> StateChanged;

        /// <summary>
        ///     Transitions to a new game state, deactivating the current state and activating the new one.
        /// </summary>
        /// <param name="newState">The state to transition to</param>
        /// <exception cref="ArgumentNullException">Thrown when newState is null</exception>
        public void ChangeState(GameStateBase newState)
        {
            if (newState == null)
            {
                throw new ArgumentNullException(nameof(newState), "New state cannot be null");
            }

            if (CurrentState != null)
            {
                CurrentState.Deactivate();
            }

            GameStateBase previousState = CurrentState;
            CurrentState = newState;
            CurrentState.Activate();

            Debug.Log($"State changed: {previousState?.GetType().Name ?? "None"} -> {newState.GetType().Name}");

            StateChanged?.Invoke(new StateChangeData { PreviousState = previousState, NewState = newState });
        }
    }

    public struct StateChangeData
    {
        public GameStateBase PreviousState;
        public GameStateBase NewState;
    }
}
