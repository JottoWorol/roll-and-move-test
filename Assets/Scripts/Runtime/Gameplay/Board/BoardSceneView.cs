using UnityEngine;

namespace Runtime.Gameplay.Board
{
    public class BoardSceneView : MonoBehaviour
    {
        [field: SerializeField] public Transform BoardParentTransform { get; private set; }

        public bool Validate() => BoardParentTransform != null;
    }
}
