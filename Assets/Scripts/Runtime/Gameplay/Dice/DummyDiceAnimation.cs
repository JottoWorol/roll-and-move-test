using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Runtime.Gameplay.Dice
{
    /// <summary>
    ///     Placeholder animation implementation that instantly snaps dice to the target rotation without visual effects.
    ///     Serves as a minimal working animation system until more elaborate rolling animations are implemented.
    /// </summary>
    public class DummyDiceAnimation : IDiceAnimation
    {
        private readonly DiceView _diceView;
        private readonly DiceSkinData _skinData;

        /// <summary>
        ///     Constructs the animation controller with references to the dice view and skin configuration.
        /// </summary>
        /// <param name="diceView">The visual component containing the transform to rotate</param>
        /// <param name="skinData">Configuration providing rotation mappings for each dice value</param>
        public DummyDiceAnimation(DiceView diceView, DiceSkinData skinData)
        {
            _diceView = diceView;
            _skinData = skinData;
        }

        /// <summary>
        ///     Raised immediately after the dice rotation is applied, signaling that the animation sequence is complete.
        /// </summary>
        public event Action OnAnimationCompleted;

        /// <summary>
        ///     Applies the target rotation instantly to display the rolled value without transition effects.
        ///     This simple implementation allows gameplay to function while more sophisticated animations are developed.
        /// </summary>
        /// <param name="targetValue">The dice face value (1-6) to rotate the model to display</param>
        /// <returns>An awaitable task that completes after rotation is applied and events are dispatched</returns>
        public async UniTask PlayAnimationAsync(int targetValue)
        {
            if (_diceView == null || _skinData == null)
            {
                Debug.LogError("DummyDiceAnimation: Missing DiceView or DiceSkinData");
                OnAnimationCompleted?.Invoke();
                return;
            }

            Quaternion targetRotation = _skinData.GetRotationForValue(targetValue);

            if (_diceView.SkinParent != null)
            {
                _diceView.SkinParent.localRotation = targetRotation;
            }

            OnAnimationCompleted?.Invoke();

            await UniTask.Yield();
        }
    }
}
