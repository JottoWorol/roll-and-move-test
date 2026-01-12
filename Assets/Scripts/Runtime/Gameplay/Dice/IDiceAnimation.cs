using System;
using Cysharp.Threading.Tasks;

namespace Runtime.Gameplay.Dice
{
    /// <summary>
    ///     Contract for dice animation implementations, allowing different visual styles (physics-based, tweening, instant) to
    ///     be swapped.
    ///     Enables the dice system to remain agnostic of how animations are executed while maintaining consistent lifecycle
    ///     events.
    /// </summary>
    public interface IDiceAnimation
    {
        /// <summary>
        ///     Raised when the animation sequence finishes, allowing gameplay systems to proceed with the rolled value.
        /// </summary>
        event Action OnAnimationCompleted;

        /// <summary>
        ///     Executes the visual animation sequence to display the target dice value.
        ///     Implementation may use physics, tweening, or instant rotation depending on the animation strategy.
        /// </summary>
        /// <param name="targetValue">The dice face value (1-6) to animate toward</param>
        /// <returns>An awaitable task that completes when the animation finishes</returns>
        UniTask PlayAnimationAsync(int targetValue);
    }
}
