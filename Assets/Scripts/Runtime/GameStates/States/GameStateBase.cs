using System;

namespace Runtime.GameStates.States
{
    /// <summary>
    ///     Base class for all game states. Manages state lifecycle and provides activation/deactivation hooks.
    /// </summary>
    public abstract class GameStateBase
    {
        public bool IsActive { get; private set; }
        public event Action Activated;
        public event Action Deactivated;

        public void Activate()
        {
            IsActive = true;
            Activated?.Invoke();
            OnActivated();
        }

        public void Deactivate()
        {
            IsActive = false;
            Deactivated?.Invoke();
            OnDeactivated();
        }

        protected virtual void OnActivated()
        {
        }

        protected virtual void OnDeactivated()
        {
        }
    }
}
