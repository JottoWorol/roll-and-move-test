using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Runtime.Gameplay.Player
{
    /// <summary>
    ///     Interface for player token animation.
    ///     Handles movement animation from one position to another.
    /// </summary>
    public interface IPlayerTokenAnimation
    {
        /// <summary>
        ///     Event triggered when animation completes
        /// </summary>
        event Action OnAnimationCompleted;

        /// <summary>
        ///     Play animation to move token from current position to target position
        /// </summary>
        /// <param name="targetPosition">Target position in world space</param>
        /// <returns>Task that completes when animation finishes</returns>
        UniTask PlayMoveAnimationAsync(Vector3 targetPosition);
    }
}
