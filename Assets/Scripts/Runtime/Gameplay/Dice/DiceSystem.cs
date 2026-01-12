using System;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using Runtime.DI;
using Runtime.Interfaces;
using UnityEngine;

namespace Runtime.Gameplay.Dice
{
    /// <summary>
    ///     Manages dice creation, initialization, and rolling during gameplay.
    /// </summary>
    public class DiceSystem : IGameSystem
    {
        private readonly List<Dice> _activeDice = new();
        private readonly DiceConfigScriptable _diceConfig;
        private readonly DiceFactory _diceFactory;
        private readonly DicePlacementView _dicePlacementView;

        public DiceSystem(DiceFactory diceFactory, AssetData assetData, SceneData sceneData)
        {
            _diceFactory = diceFactory ?? throw new ArgumentNullException(nameof(diceFactory));

            if (assetData == null || assetData.DiceConfig == null)
            {
                throw new ArgumentNullException(nameof(assetData), "AssetData or DiceConfig cannot be null");
            }

            if (sceneData == null || sceneData.DicePlacementView == null)
            {
                throw new ArgumentNullException(nameof(sceneData), "SceneData or DicePlacementView cannot be null");
            }

            _diceConfig = assetData.DiceConfig;
            _dicePlacementView = sceneData.DicePlacementView;
        }

        public async UniTask InitializeAsync()
        {
            int diceToCreate = _diceConfig.InitialDicePositions.Length;

            List<UniTask<Dice>> createTasks = new();
            for (int i = 0; i < diceToCreate; i++)
            {
                createTasks.Add(_diceFactory.CreateDiceAsync());
            }

            Dice[] diceArray = await UniTask.WhenAll(createTasks);

            for (int i = 0; i < diceArray.Length; i++)
            {
                Dice dice = diceArray[i];
                Vector2 position = _diceConfig.InitialDicePositions[i];
                Vector3 worldPosition =
                    _dicePlacementView.PlacementZeroPoint.TransformPoint(new Vector3(position.x, 0f, position.y));
                dice.SetPosition(worldPosition);
                dice.SetVisible(true);
                _activeDice.Add(dice);
            }

            Debug.Log($"DiceSystem initialized with {_activeDice.Count} dice");
        }

        /// <summary>
        ///     Rolls all active dice and returns the sum of their values.
        /// </summary>
        public async UniTask<int> RollAllDiceAsync()
        {
            UniTask<int>[] rollTasks = _activeDice.Select(dice => dice.RollAsync()).ToArray();
            int[] values = await UniTask.WhenAll(rollTasks);
            int total = values.Sum();
            return total;
        }
    }
}
