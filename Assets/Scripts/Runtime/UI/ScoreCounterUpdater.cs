using System;
using Cysharp.Threading.Tasks;
using Runtime.Interfaces;
using UnityEngine;

namespace Runtime.UI
{
    /// <summary>
    ///     Observes ScoreSystem and updates ScoreCounterController with score changes.
    ///     Single responsibility: Bridge between ScoreSystem and ScoreCounterController.
    ///     Works purely with interfaces - no direct UI logic.
    /// </summary>
    public class ScoreCounterUpdater : IDisposable, IGameSystem
    {
        private readonly IScoreCounterController _scoreCounterController;
        private readonly IScoreSystem _scoreSystem;

        public ScoreCounterUpdater(IScoreCounterController scoreCounterController, IScoreSystem scoreSystem)
        {
            _scoreCounterController =
                scoreCounterController ?? throw new ArgumentNullException(nameof(scoreCounterController));
            _scoreSystem = scoreSystem ?? throw new ArgumentNullException(nameof(scoreSystem));
        }

        public void Dispose()
        {
            if (_scoreSystem != null)
            {
                _scoreSystem.OnScoreChanged -= HandleScoreChanged;
            }
        }

        public UniTask InitializeAsync()
        {
            _scoreSystem.OnScoreChanged += HandleScoreChanged;
            _scoreCounterController.SetScoreImmediate(_scoreSystem.CurrentScore);
            Debug.Log("ScoreCounterUpdater initialized successfully");
            return UniTask.CompletedTask;
        }

        private void HandleScoreChanged(int newScore) => _scoreCounterController.SetScoreAnimated(newScore);
    }
}
