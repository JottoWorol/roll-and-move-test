using System;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Runtime.DI;
using Runtime.Interfaces;
using UnityEngine;

namespace Runtime.UI
{
    /// <summary>
    ///     Controller for the score counter that handles score updates with animation.
    /// </summary>
    public class ScoreCounterController : IScoreCounterController, IGameSystem
    {
        private const float AnimationDuration = 0.5f;

        private readonly ScoreCounterView _view;
        private Tween _currentAnimation;
        private int _currentScore;

        public ScoreCounterController(SceneData sceneData)
        {
            if (sceneData == null || sceneData.CanvasView == null || sceneData.CanvasView.ScoreCounterView == null)
            {
                throw new ArgumentNullException(nameof(sceneData), "SceneData or ScoreCounterView cannot be null");
            }

            _view = sceneData.CanvasView.ScoreCounterView;

            if (!_view.Validate())
            {
                throw new ArgumentException("ScoreCounterView validation failed", nameof(sceneData));
            }
        }

        public UniTask InitializeAsync()
        {
            _currentScore = 0;
            _view.SetScore(_currentScore);
            Debug.Log("ScoreCounterController initialized successfully");
            return UniTask.CompletedTask;
        }

        public void SetScoreAnimated(int newScore)
        {
            KillCurrentAnimation();

            int startScore = _currentScore;
            _currentScore = newScore;

            if (startScore == newScore)
            {
                _view.SetScore(newScore);
                return;
            }

            DOTween.To(
                () => startScore,
                x => _view.SetScore(Mathf.FloorToInt(x)),
                newScore,
                AnimationDuration
            ).OnComplete(() => { _view.SetScore(newScore); });
        }

        public void SetScoreImmediate(int score)
        {
            KillCurrentAnimation();
            _currentScore = score;
            _view.SetScore(score);
        }

        private void KillCurrentAnimation()
        {
            if (_currentAnimation != null && _currentAnimation.IsActive())
            {
                _currentAnimation.Kill();
            }

            _currentAnimation = null;
        }

        public void Cleanup() => KillCurrentAnimation();
    }
}
