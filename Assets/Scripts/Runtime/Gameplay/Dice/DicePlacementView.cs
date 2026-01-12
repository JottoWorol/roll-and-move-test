using UnityEngine;

namespace Runtime.Gameplay.Dice
{
    public class DicePlacementView : MonoBehaviour
    {
        [field: SerializeField] public Transform PlacementZeroPoint { get; private set; }

        public bool Validate() => PlacementZeroPoint != null;
    }
}
