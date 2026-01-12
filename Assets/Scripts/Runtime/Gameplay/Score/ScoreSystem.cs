using System;
using Cysharp.Threading.Tasks;
using Runtime.DI;
using Runtime.Gameplay.Board;
using Runtime.Gameplay.Player;
using Runtime.Interfaces;
using UnityEngine;

namespace Runtime.Gameplay.Score
{
    /// <summary>
    ///     System responsible for tracking and updating player score.
    ///     Listens to player movement events and awards points based on node types traversed.
    /// </summary>
    public class ScoreSystem : IGameSystem, IScoreSystem, IDisposable
    {
        private readonly PlayerMove _playerMove;
        private readonly ScoreConfigScriptable _scoreConfig;

        private bool _isInitialized;

        public ScoreSystem(PlayerMove playerMove, AssetData assetData)
        {
            if (assetData == null || assetData.ScoreConfig == null)
            {
                throw new ArgumentNullException(nameof(assetData), "AssetData or ScoreConfig cannot be null");
            }

            _playerMove = playerMove ?? throw new ArgumentNullException(nameof(playerMove));
            _scoreConfig = assetData.ScoreConfig;
        }

        public void Dispose()
        {
            if (_playerMove != null)
            {
                _playerMove.MovedToNode -= HandleNodesTraversed;
            }

            _isInitialized = false;
            Debug.Log("ScoreSystem disposed");
        }

        public UniTask InitializeAsync()
        {
            if (_isInitialized)
            {
                throw new InvalidOperationException("ScoreSystem is already initialized");
            }

            if (_playerMove == null)
            {
                throw new InvalidOperationException("PlayerMove cannot be null");
            }

            if (_scoreConfig == null)
            {
                throw new InvalidOperationException("ScoreConfig cannot be null");
            }

            CurrentScore = 0;
            _playerMove.MovedToNode += HandleNodesTraversed;
            _isInitialized = true;

            Debug.Log("ScoreSystem initialized successfully");

            return UniTask.CompletedTask;
        }

        public event Action<int> OnScoreChanged;

        public int CurrentScore { get; private set; }

        private void HandleNodesTraversed(INode node)
        {
            if (node == null)
            {
                Debug.LogError("Traversed node cannot be null");
                return;
            }

            int scoreGained = 0;

            if (node?.NodeType == NodeType.Starting)
            {
                scoreGained += _scoreConfig.StartingNodeReward;
            }

            if (scoreGained > 0)
            {
                AddScore(scoreGained);
            }
        }

        private void AddScore(int amount)
        {
            CurrentScore += amount;
            Debug.Log($"Score updated: +{amount} (Total: {CurrentScore})");
            OnScoreChanged?.Invoke(CurrentScore);
        }

        public void ResetScore()
        {
            CurrentScore = 0;
            OnScoreChanged?.Invoke(CurrentScore);
            Debug.Log("Score reset to 0");
        }
    }
}
