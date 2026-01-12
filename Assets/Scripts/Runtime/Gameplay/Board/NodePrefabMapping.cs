using System;
using UnityEngine;

namespace Runtime.Gameplay.Board
{
    /// <summary>
    ///     Serializable data structure mapping a node type to its NodeView prefab.
    ///     The NodeView prefab contains all visuals inside.
    /// </summary>
    [Serializable]
    public class NodePrefabMapping
    {
        /// <summary>
        ///     The node type this mapping represents.
        /// </summary>
        [field: SerializeField]
        public NodeType NodeType { get; set; }

        /// <summary>
        ///     The NodeView prefab to instantiate for this node type.
        ///     This prefab contains all the visual elements as children.
        /// </summary>
        [field: SerializeField]
        public NodeView NodeViewPrefab { get; set; }
    }
}
