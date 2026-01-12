using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Runtime.Gameplay.Player
{
    /// <summary>
    ///     Dummy implementation of player token animation that instantly moves to target position.
    /// </summary>
    public class DummyPlayerTokenAnimation : IPlayerTokenAnimation
    {
        private readonly float _moveDuration = 0.3f; // Short duration for instant feel

        private readonly IPlayerView _playerView;

        public DummyPlayerTokenAnimation(IPlayerView playerView) =>
            _playerView = playerView ?? throw new ArgumentNullException(nameof(playerView));

        public event Action OnAnimationCompleted;

        public async UniTask PlayMoveAnimationAsync(Vector3 targetPosition)
        {
            if (_playerView == null || _playerView.PlayerTransform == null)
            {
                OnAnimationCompleted?.Invoke();
                return;
            }

            // For dummy implementation, just move instantly to target position
            _playerView.PlayerTransform.position = targetPosition;

            // Simulate a short animation duration
            await UniTask.Delay(TimeSpan.FromSeconds(_moveDuration));

            // Notify completion
            OnAnimationCompleted?.Invoke();
        }
    }
}
