using System;
using Cysharp.Threading.Tasks;
using Runtime.DI;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Runtime.Gameplay.Player
{
    /// <summary>
    ///     Factory for creating player instances.
    ///     Instantiates PlayerView without pooling (single instance).
    ///     Knows about concrete implementations but returns interfaces.
    /// </summary>
    public class PlayerFactory
    {
        private readonly PlayerConfigScriptable _playerConfig;
        private readonly PlayerView _playerViewPrefab;

        public PlayerFactory(AssetData assetData)
        {
            if (assetData == null || assetData.PlayerConfig == null)
            {
                throw new ArgumentNullException(nameof(assetData), "AssetData or PlayerConfig is null");
            }

            _playerViewPrefab = assetData.PlayerConfig.PlayerPrefab;
            _playerConfig = assetData.PlayerConfig;
        }

        /// <summary>
        ///     Create a new player instance
        /// </summary>
        /// <param name="initialPosition">Initial position for the player</param>
        /// <returns>Created IPlayerData instance containing IPlayerView</returns>
        /// <exception cref="InvalidOperationException">Thrown when PlayerView prefab is not assigned</exception>
        public async UniTask<IPlayerData> CreatePlayerAsync(Vector3 initialPosition)
        {
            if (_playerViewPrefab == null)
            {
                throw new InvalidOperationException("PlayerView prefab is not assigned");
            }

            PlayerView playerView = Object.Instantiate(_playerViewPrefab);
            playerView.transform.position = initialPosition;

            if (_playerConfig != null)
            {
                ApplyPlayerConfiguration(playerView, _playerConfig);
            }

            IPlayerData playerData = new PlayerData(playerView);

            await UniTask.Yield();
            return playerData;
        }

        private void ApplyPlayerConfiguration(PlayerView playerView, PlayerConfigScriptable config)
        {
            if (config != null)
            {
                if (config.InitialScale != Vector3.one)
                {
                    playerView.transform.localScale = config.InitialScale;
                }
            }
        }

        /// <summary>
        ///     Destroy a player instance
        /// </summary>
        public void DestroyPlayer(IPlayerData playerData)
        {
            if (playerData?.PlayerView is PlayerView playerView && playerView != null && playerView.gameObject != null)
            {
                Object.Destroy(playerView.gameObject);
            }
        }
    }
}
