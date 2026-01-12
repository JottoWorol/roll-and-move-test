using Runtime.Gameplay.Board;
using Runtime.Gameplay.Dice;
using Runtime.UI;
using UnityEngine;

namespace Runtime.DI
{
    public class SceneData : MonoBehaviour
    {
        [field: SerializeField] public BoardSceneView BoardSceneView { get; private set; }
        [field: SerializeField] public DicePlacementView DicePlacementView { get; private set; }
        [field: SerializeField] public CanvasView CanvasView { get; private set; }

        public bool Validate() =>
            BoardSceneView != null
            && DicePlacementView != null
            && CanvasView != null;
    }
}
