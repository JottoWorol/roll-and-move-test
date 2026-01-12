using System;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace Runtime.Gameplay.Player
{
    /// <summary>
    ///     DOTween-based implementation of player token animation that smoothly moves
    ///     the player from current position to target position on the same horizontal plane.
    ///     Handles animation interruption robustly by immediately placing player at final position.
    /// </summary>
    public class DOTweenPlayerTokenAnimation : IPlayerTokenAnimation
    {
        private readonly IPlayerView _playerView;
        private Tween _currentTween;

        public DOTweenPlayerTokenAnimation(IPlayerView playerView) =>
            _playerView = playerView ?? throw new ArgumentNullException(nameof(playerView));

        /// <summary>
        ///     Animation duration in seconds
        /// </summary>
        public float AnimationDuration { get; set; } = 0.5f;

        /// <summary>
        ///     Ease type for the movement animation
        /// </summary>
        public Ease MovementEase { get; set; } = Ease.OutQuad;

        public event Action OnAnimationCompleted;

        public async UniTask PlayMoveAnimationAsync(Vector3 targetPosition)
        {
            if (_playerView == null || _playerView.PlayerTransform == null)
            {
                OnAnimationCompleted?.Invoke();
                return;
            }

            // Store current position for potential interruption handling
            Vector3 startPosition = _playerView.PlayerTransform.position;

            // Ensure we're on the same horizontal plane (keep Y coordinate from start)
            targetPosition.y = startPosition.y;

            // Kill any existing animation
            KillCurrentAnimation();

            // Create new movement tween
            _currentTween = _playerView.PlayerTransform
                .DOMove(targetPosition, AnimationDuration)
                .SetEase(MovementEase)
                .OnComplete(() => { OnAnimationCompleted?.Invoke(); })
                .OnKill(() =>
                {
                    // If animation is killed/interrupted, place player at final position immediately
                    if (_playerView != null && _playerView.PlayerTransform != null)
                    {
                        _playerView.PlayerTransform.position = targetPosition;
                    }
                });

            // Wait for animation to complete using UniTask extension
            try
            {
                await _currentTween.ToUniTask();
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"Player movement animation interrupted: {ex.Message}");
                // Ensure player is at final position even if animation was interrupted
                if (_playerView != null && _playerView.PlayerTransform != null)
                {
                    _playerView.PlayerTransform.position = targetPosition;
                }
            }
        }

        /// <summary>
        ///     Kill the current animation if it's running
        /// </summary>
        private void KillCurrentAnimation()
        {
            if (_currentTween != null && _currentTween.IsActive())
            {
                _currentTween.Kill();
            }

            _currentTween = null;
        }

        /// <summary>
        ///     Clean up any active animations
        /// </summary>
        public void Cleanup() => KillCurrentAnimation();
    }
}
