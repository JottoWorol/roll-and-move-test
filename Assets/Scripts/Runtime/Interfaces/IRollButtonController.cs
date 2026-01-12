using System;

namespace Runtime.Interfaces
{
    /// <summary>
    ///     Interface for roll button controller
    /// </summary>
    public interface IRollButtonController
    {
        event Action OnRollButtonClicked;
        void SetInteractable(bool interactable);
    }
}
