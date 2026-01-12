using UnityEngine;

namespace Runtime.Gameplay.Board
{
    /// <summary>
    ///     Passive MonoBehaviour component representing the visual GameObject for a board node in the scene.
    ///     Managed by the object pool. All visuals are children of this prefab.
    ///     Contains no runtime data or logic about node type.
    /// </summary>
    public class NodeView : MonoBehaviour, INodeView
    {
        [field: SerializeField] public Transform TokenPlacementPoint { get; private set; }

        /// <summary>
        ///     Sets the position and rotation of this view.
        /// </summary>
        /// <param name="position">World position</param>
        /// <param name="rotation">World rotation</param>
        public void SetTransform(Vector3 position, Quaternion rotation)
        {
            transform.position = position;
            transform.rotation = rotation;
        }

        public void Destroy() => Destroy(gameObject);
    }
}
