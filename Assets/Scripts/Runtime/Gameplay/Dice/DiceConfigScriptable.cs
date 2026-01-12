using UnityEngine;

namespace Runtime.Gameplay.Dice
{
    /// <summary>
    ///     ScriptableObject asset containing dice system configuration, loaded at game startup.
    ///     Centralizes prefab references and default settings for the dice factory to use across all game sessions.
    /// </summary>
    [CreateAssetMenu(fileName = "DiceConfig", menuName = "Gameplay/Dice Config", order = 1)]
    public class DiceConfigScriptable : ScriptableObject
    {
        /// <summary>
        ///     Template prefab for creating dice view instances, used by the object pool for efficient instantiation.
        /// </summary>
        [field: SerializeField]
        public DiceView DiceViewPrefab { get; private set; }

        /// <summary>
        ///     Default visual appearance and rotation mappings for dice, applied when no custom skin is specified.
        /// </summary>
        [field: SerializeField]
        public DiceSkinData DefaultSkinData { get; private set; }

        /// <summary>
        ///     Array of initial positions to place dice at the start of the game.
        ///     Number of positions determines how many dice to create initially.
        /// </summary>
        [field: SerializeField]
        public Vector2[] InitialDicePositions { get; private set; }
    }
}
