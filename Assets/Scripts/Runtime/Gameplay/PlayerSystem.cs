using System;
using Cysharp.Threading.Tasks;
using Runtime.Gameplay.Player;
using Runtime.Interfaces;
using UnityEngine;

namespace Runtime.Gameplay
{
    /// <summary>
    ///     System responsible for player creation and movement initialization.
    ///     Encapsulates player factory and movement system initialization.
    /// </summary>
    public class PlayerSystem : IGameSystem
    {
        private readonly PlayerFactory _playerFactory;
        private readonly PlayerMove _playerMove;

        public PlayerSystem(PlayerFactory playerFactory, PlayerMove playerMove)
        {
            _playerFactory = playerFactory ?? throw new ArgumentNullException(nameof(playerFactory));
            _playerMove = playerMove ?? throw new ArgumentNullException(nameof(playerMove));
        }

        public IPlayerData PlayerData { get; private set; }

        public bool IsInitialized { get; private set; }

        public async UniTask InitializeAsync()
        {
            if (IsInitialized)
            {
                Debug.LogWarning("PlayerSystem is already initialized");
                return;
            }

            // Create the player
            PlayerData = await _playerFactory.CreatePlayerAsync(Vector3.zero);

            if (PlayerData == null)
            {
                throw new InvalidOperationException(
                    "PlayerSystem: Failed to create player - PlayerFactory returned null");
            }

            // Initialize player movement with the created player
            _playerMove.Initialize(PlayerData);

            if (!_playerMove.IsInitialized)
            {
                throw new InvalidOperationException("PlayerSystem: Failed to initialize PlayerMove");
            }

            IsInitialized = true;
            Debug.Log("PlayerSystem initialized successfully");
        }
    }
}
