using System;
using Cysharp.Threading.Tasks;
using Runtime.DI;
using Runtime.Utils;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Runtime.Gameplay.Dice
{
    /// <summary>
    ///     Factory for creating and managing dice instances with object pooling for performance optimization.
    ///     Handles instantiation, dependency injection, and lifecycle management of dice throughout the game session.
    /// </summary>
    public class DiceFactory
    {
        private readonly DiceSkinData _defaultSkinData;
        private readonly GameObjectPool<DiceView> _diceViewPool;

        /// <summary>
        ///     Initializes the factory with configuration data and pre-warms the dice view pool.
        ///     Called during game startup to prepare resources before gameplay begins.
        /// </summary>
        /// <exception cref="ArgumentNullException">Thrown when assetData or DiceConfig is null</exception>
        public DiceFactory(AssetData assetData)
        {
            if (assetData == null || assetData.DiceConfig == null)
            {
                throw new ArgumentNullException(nameof(assetData), "AssetData or DiceConfig is null");
            }

            _defaultSkinData = assetData.DiceConfig.DefaultSkinData;
            _diceViewPool = new GameObjectPool<DiceView>(assetData.DiceConfig.DiceViewPrefab, null, 4)
            {
                UseSetActiveOnStateChange = false
            };
            _diceViewPool.InitializeSync(2);
        }

        /// <summary>
        ///     Creates a fully configured dice instance ready for gameplay, assembling view, skin, value provider, and animation.
        ///     Retrieves a pooled view, instantiates the visual skin, and wires up all dependencies before returning.
        /// </summary>
        /// <returns>An initialized dice ready to be rolled by gameplay systems</returns>
        /// <exception cref="InvalidOperationException">Thrown when dice skin data is not available</exception>
        public async UniTask<Dice> CreateDiceAsync()
        {
            if (_defaultSkinData == null)
            {
                throw new InvalidOperationException("No default dice skin data available");
            }

            DiceView diceView = _diceViewPool.Get();
            diceView.transform.position = Vector3.zero;
            diceView.transform.rotation = Quaternion.identity;

            if (diceView.CurrentSkin == null)
            {
                GameObject skinInstance = Object.Instantiate(_defaultSkinData.SkinPrefab, diceView.SkinParent);
                diceView.SetCurrentSkin(skinInstance);
            }

            IDiceValueProvider valueProvider = new RandomFairValueProvider();

            IDiceAnimation animation = new DOTweenDiceAnimation(diceView, _defaultSkinData);

            Dice dice = new(diceView, _defaultSkinData, valueProvider, animation);
            dice.SetVisible(false);
            await dice.InitializeAsync();

            return dice;
        }

        /// <summary>
        ///     Destroys all pooled dice views and clears factory state, typically called during game shutdown.
        /// </summary>
        public void Clear() => _diceViewPool.Clear();
    }
}
