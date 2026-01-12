using UnityEngine;

namespace Runtime.Gameplay.Board
{
    /// <summary>
    ///     ScriptableObject containing board system configuration, loaded at game startup.
    ///     Centralizes NodeView prefab references, node type mappings, and instantiation settings.
    /// </summary>
    [CreateAssetMenu(fileName = "BoardConfig", menuName = "Gameplay/Board Config", order = 1)]
    public class BoardConfigScriptable : ScriptableObject
    {
        /// <summary>
        ///     Mappings from node types to their NodeView prefabs.
        ///     Each node type should have exactly one mapping entry.
        /// </summary>
        [field: SerializeField]
        public NodePrefabMapping[] NodePrefabMappings { get; private set; }

        /// <summary>
        ///     Additional spacing to apply between nodes during instantiation.
        ///     This value is multiplied with the base spacing from the board definition.
        /// </summary>
        [field: SerializeField]
        public float NodeSpacingMultiplier { get; private set; } = 1.0f;

        /// <summary>
        ///     Gets the complete mapping for a specific node type.
        /// </summary>
        /// <param name="nodeType">The node type to get the mapping for</param>
        /// <returns>The NodePrefabMapping, or null if no mapping exists</returns>
        public NodePrefabMapping GetMappingForNodeType(NodeType nodeType)
        {
            if (NodePrefabMappings == null || NodePrefabMappings.Length == 0)
            {
                Debug.LogWarning($"No node prefab mappings configured in {name}");
                return null;
            }

            foreach (NodePrefabMapping mapping in NodePrefabMappings)
            {
                if (mapping.NodeType == nodeType)
                {
                    return mapping;
                }
            }

            Debug.LogWarning($"No mapping found for NodeType.{nodeType} in {name}");
            return null;
        }
    }
}
