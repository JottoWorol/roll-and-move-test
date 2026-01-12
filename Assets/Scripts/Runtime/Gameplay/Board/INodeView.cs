using UnityEngine;

namespace Runtime.Gameplay.Board
{
    /// <summary>
    ///     Interface for a passive node view component that manages visual representation.
    ///     Contains no runtime data or logic, only visual management.
    ///     All visuals are part of the NodeView prefab.
    /// </summary>
    public interface INodeView
    {
        Transform TokenPlacementPoint { get; }

        /// <summary>
        ///     Sets the position and rotation of this view.
        /// </summary>
        /// <param name="position">World position</param>
        /// <param name="rotation">World rotation</param>
        void SetTransform(Vector3 position, Quaternion rotation);

        void Destroy();
    }
}
