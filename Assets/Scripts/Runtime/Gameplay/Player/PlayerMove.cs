using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Runtime.Gameplay.Board;
using UnityEngine;

namespace Runtime.Gameplay.Player
{
    /// <summary>
    ///     System for handling player movement between nodes.
    ///     Knows nothing about nodes - only moves player view in Vector3 space.
    ///     Uses interfaces to decouple from concrete implementations.
    /// </summary>
    public class PlayerMove : IDisposable
    {
        private const int MaxNodesToTraverse = 500;
        private IPlayerTokenAnimation _animation;

        private IPlayerView _playerView;

        public bool IsInitialized { get; private set; }

        public bool IsMoving { get; private set; }

        public void Dispose()
        {
            if (_animation != null)
            {
                _animation.OnAnimationCompleted -= HandleAnimationCompleted;
                if (_animation is DOTweenPlayerTokenAnimation dweenAnimation)
                {
                    dweenAnimation.Cleanup();
                }
            }

            _playerView = null;
            _animation = null;
            IsInitialized = false;
            IsMoving = false;
        }

        public event Action<Vector3> OnMovementStarted;
        public event Action<Vector3> OnMovementCompleted;
        public event Action<INode> MovedToNode;

        /// <summary>
        ///     Initialize the moving system with player data
        /// </summary>
        /// <exception cref="ArgumentNullException">Thrown when playerData or PlayerView is null</exception>
        /// <exception cref="InvalidOperationException">Thrown when already initialized</exception>
        public void Initialize(IPlayerData playerData)
        {
            if (IsInitialized)
            {
                throw new InvalidOperationException("PlayerMove is already initialized");
            }

            if (playerData == null)
            {
                throw new ArgumentNullException(nameof(playerData));
            }

            _playerView = playerData.PlayerView;

            if (_playerView == null)
            {
                throw new ArgumentNullException(nameof(playerData), "PlayerView in PlayerData cannot be null");
            }

            _animation = new DOTweenPlayerTokenAnimation(_playerView);
            _animation.OnAnimationCompleted += HandleAnimationCompleted;

            IsInitialized = true;

            Debug.Log("PlayerMove initialized successfully");
        }

        /// <summary>
        ///     Move player from origin to destination node along the path.
        /// </summary>
        /// <exception cref="InvalidOperationException">Thrown when not initialized or already moving</exception>
        /// <exception cref="ArgumentNullException">Thrown when origin or destination is null</exception>
        public async UniTask MoveFromToAsync(INode origin, INode destination)
        {
            if (!IsInitialized)
            {
                throw new InvalidOperationException("PlayerMove must be initialized before moving");
            }

            if (IsMoving)
            {
                throw new InvalidOperationException("Player is already moving");
            }

            if (origin == null)
            {
                throw new ArgumentNullException(nameof(origin));
            }

            if (destination == null)
            {
                throw new ArgumentNullException(nameof(destination));
            }

            // Gather the path from origin to destination
            List<INode> path = new();
            INode current = origin;
            int nodesTraversed = 0;
            while (true)
            {
                path.Add(current);
                if (current == destination)
                {
                    break;
                }

                current = current.NextNode;
                nodesTraversed++;
                if (nodesTraversed > MaxNodesToTraverse)
                {
                    throw new InvalidOperationException("Exceeded maximum nodes to traverse while finding path");
                }

                if (current == origin)
                {
                    throw new InvalidOperationException("Destination node is not reachable from origin");
                }
            }

            // Move along the path, starting from the second node
            for (int i = 1; i < path.Count; i++)
            {
                Vector3 targetPosition = path[i].GetTokenPlacementPosition();
                await MoveToPositionAsync(targetPosition);
                MovedToNode?.Invoke(path[i]);
            }
        }

        /// <summary>
        ///     Immediately positions the player at the specified node without animation.
        /// </summary>
        /// <exception cref="InvalidOperationException">Thrown when not initialized</exception>
        /// <exception cref="ArgumentNullException">Thrown when node is null</exception>
        public void MoveToNodeImmediate(INode node)
        {
            if (!IsInitialized)
            {
                throw new InvalidOperationException("PlayerMove must be initialized before moving");
            }

            if (node == null)
            {
                throw new ArgumentNullException(nameof(node));
            }

            Vector3 targetPosition = node.GetTokenPlacementPosition();

            if (_playerView != null && _playerView.PlayerTransform != null)
            {
                _playerView.PlayerTransform.position = targetPosition;
            }
        }

        private async UniTask MoveToPositionAsync(Vector3 targetPosition)
        {
            if (_playerView == null || _playerView.PlayerTransform == null)
            {
                throw new InvalidOperationException("PlayerView or PlayerTransform is null");
            }

            IsMoving = true;
            OnMovementStarted?.Invoke(targetPosition);

            try
            {
                await _animation.PlayMoveAnimationAsync(targetPosition);
                _playerView.PlayerTransform.position = targetPosition;
                OnMovementCompleted?.Invoke(targetPosition);
            }
            finally
            {
                IsMoving = false;
            }
        }

        private void HandleAnimationCompleted()
        {
            if (IsMoving)
            {
                IsMoving = false;
            }
        }
    }
}
