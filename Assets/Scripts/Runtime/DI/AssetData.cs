using Runtime.Gameplay.Board;
using Runtime.Gameplay.Dice;
using Runtime.Gameplay.Player;
using Runtime.Gameplay.Score;
using UnityEngine;

namespace Runtime.DI
{
    public class AssetData : MonoBehaviour
    {
        [field: SerializeField] public DiceConfigScriptable DiceConfig { get; private set; }
        [field: SerializeField] public BoardConfigScriptable BoardConfig { get; private set; }
        [field: SerializeField] public PlayerConfigScriptable PlayerConfig { get; private set; }
        [field: SerializeField] public BoardDefinitionScriptable BoardDefinition { get; private set; }
        [field: SerializeField] public ScoreConfigScriptable ScoreConfig { get; private set; }
    }
}
