using UnityEngine;

namespace Runtime.Gameplay.Score
{
    /// <summary>
    ///     ScriptableObject asset containing score system configuration.
    ///     Defines reward values for different node types.
    /// </summary>
    [CreateAssetMenu(fileName = "ScoreConfig", menuName = "Gameplay/Score Config", order = 3)]
    public class ScoreConfigScriptable : ScriptableObject
    {
        /// <summary>
        ///     Score reward value when player passes or lands on a Starting node.
        /// </summary>
        [field: SerializeField]
        public int StartingNodeReward { get; private set; } = 100;
    }
}
