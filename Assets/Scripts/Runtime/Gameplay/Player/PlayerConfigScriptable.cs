using UnityEngine;

namespace Runtime.Gameplay.Player
{
    [CreateAssetMenu(fileName = "PlayerConfigScriptable", menuName = "Gameplay/PlayerConfigScriptable")]
    public class PlayerConfigScriptable : ScriptableObject
    {
        [field: SerializeField] public PlayerView PlayerPrefab { get; private set; }
        [field: SerializeField] public Vector3 InitialScale { get; private set; } = Vector3.one;
    }
}
