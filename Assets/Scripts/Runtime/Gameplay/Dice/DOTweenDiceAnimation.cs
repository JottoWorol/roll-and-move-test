using System;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Runtime.Gameplay.Dice
{
    /// <summary>
    ///     DOTween-based animation implementation that performs a jumping and spinning sequence to display the rolled dice
    ///     value.
    /// </summary>
    public class DOTweenDiceAnimation : IDiceAnimation
    {
        // Animation parameters
        private const float JumpHeight = 1.0f;
        private const float JumpDuration = 0.4f;
        private const float RotateDuration = 0.4f;
        private const float LandDuration = 0.2f;
        private const float FinalRotateDuration = 0.2f;
        private const int MinRotateSpins = 3;
        private const int MaxRotateSpins = 7;

        private readonly DiceView _diceView;
        private readonly DiceSkinData _skinData;
        private Sequence _currentTween;

        /// <summary>
        ///     Constructs the animation controller with references to the dice view and skin configuration.
        /// </summary>
        /// <param name="diceView">The visual component containing the transform to animate</param>
        /// <param name="skinData">Configuration providing rotation mappings for each dice value</param>
        public DOTweenDiceAnimation(DiceView diceView, DiceSkinData skinData)
        {
            _diceView = diceView;
            _skinData = skinData;
        }

        /// <summary>
        ///     Raised when the animation sequence finishes.
        /// </summary>
        public event Action OnAnimationCompleted;

        /// <summary>
        ///     Plays the animation sequence: jump up, spin while in air, land back, and set the final rotation.
        ///     Handles killing any ongoing animation if called repeatedly.
        /// </summary>
        /// <param name="targetValue">The dice face value (1-6) to animate toward</param>
        /// <returns>An awaitable task that completes when the animation finishes</returns>
        public async UniTask PlayAnimationAsync(int targetValue)
        {
            if (_diceView == null || _skinData == null)
            {
                Debug.LogError("DOTweenDiceAnimation: Missing DiceView or DiceSkinData");
                OnAnimationCompleted?.Invoke();
                return;
            }

            // Kill any ongoing animation
            _currentTween?.Kill();

            Vector3 initialPos = _diceView.transform.position;
            Vector3 jumpPos = initialPos + Vector3.up * JumpHeight;
            Quaternion targetRotation = _skinData.GetRotationForValue(targetValue);

            _currentTween = DOTween.Sequence()
                .Append(_diceView.SkinParent.DOLocalRotate(GenerateRandomRotationAngles(), RotateDuration,
                    RotateMode.FastBeyond360))
                .Join(_diceView.transform.DOMove(jumpPos, JumpDuration).SetEase(Ease.OutQuad))
                .Append(_diceView.transform.DOMove(initialPos, LandDuration).SetEase(Ease.InQuad))
                .Join(_diceView.SkinParent.DOLocalRotateQuaternion(targetRotation, FinalRotateDuration))
                .OnComplete(() => OnAnimationCompleted?.Invoke());

            await _currentTween.ToUniTask();
        }

        /// <summary>
        ///     Generates random rotation angles for the spinning animation to add variety to each dice roll.
        /// </summary>
        /// <returns>A Vector3 containing random rotation angles in degrees</returns>
        private Vector3 GenerateRandomRotationAngles()
        {
            int rotateSpins = Random.Range(MinRotateSpins, MaxRotateSpins + 1);
            float xAngle = Random.Range(-180f, 180f);
            float yAngle = 360f * rotateSpins;
            float zAngle = Random.Range(-180f, 180f);
            return new Vector3(xAngle, yAngle, zAngle);
        }
    }
}
