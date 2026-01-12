using UnityEngine;

namespace Runtime.Gameplay.Player
{
    /// <summary>
    ///     Interface for player view representation.
    ///     Provides access to player visual components without exposing implementation details.
    /// </summary>
    public interface IPlayerView
    {
        /// <summary>
        ///     The transform of the player token (for movement and positioning)
        /// </summary>
        Transform PlayerTransform { get; }
    }
}
