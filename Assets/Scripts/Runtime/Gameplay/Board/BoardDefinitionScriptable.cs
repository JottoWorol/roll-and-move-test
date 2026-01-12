using System;
using System.Collections.Generic;
using UnityEngine;

namespace Runtime.Gameplay.Board
{
    /// <summary>
    ///     ScriptableObject that defines the board layout as an ordered list of nodes.
    ///     This allows for data-driven board design that can be easily edited in the Unity Editor.
    /// </summary>
    [CreateAssetMenu(fileName = "BoardDefinition", menuName = "Gameplay/Board Definition", order = 1)]
    public class BoardDefinitionScriptable : ScriptableObject
    {
        /// <summary>
        ///     Ordered list of nodes that define the board path.
        ///     Nodes should be arranged in clockwise traversal order.
        /// </summary>
        [Tooltip("Ordered list of nodes that define the board path in clockwise traversal order.")]
        public List<BoardNode> nodes = new();

        /// <summary>
        ///     Gets the total number of nodes in this board definition.
        /// </summary>
        public int NodeCount => nodes.Count;

        /// <summary>
        ///     Gets a node at the specified index.
        /// </summary>
        /// <param name="index">Index of the node to retrieve</param>
        /// <returns>BoardNode at the specified index</returns>
        /// <exception cref="System.ArgumentOutOfRangeException">Thrown when index is out of range</exception>
        public BoardNode GetNode(int index)
        {
            if (index < 0 || index >= NodeCount)
            {
                throw new ArgumentOutOfRangeException(nameof(index),
                    $"Node index {index} is out of range. Board has {NodeCount} nodes.");
            }

            return nodes[index];
        }

        /// <summary>
        ///     Gets a node at the specified index with wrap-around support.
        ///     Useful for circular board traversal.
        /// </summary>
        /// <param name="index">Index of the node to retrieve (can be any integer)</param>
        /// <returns>BoardNode at the wrapped index</returns>
        /// <exception cref="System.InvalidOperationException">Thrown when there are no nodes</exception>
        public BoardNode GetNodeWrapped(int index)
        {
            if (NodeCount == 0)
            {
                throw new InvalidOperationException("Cannot get wrapped node from empty board definition.");
            }

            // Handle negative indices and wrap around
            int wrappedIndex = index % NodeCount;
            if (wrappedIndex < 0)
            {
                wrappedIndex += NodeCount;
            }

            return nodes[wrappedIndex];
        }

        /// <summary>
        ///     Validates that the board definition is properly configured.
        /// </summary>
        /// <returns>True if the board definition is valid, false otherwise</returns>
        public bool Validate()
        {
            if (NodeCount == 0)
            {
                Debug.LogWarning("Board definition has no nodes.");
                return false;
            }

            // Check for null or invalid nodes
            for (int i = 0; i < NodeCount; i++)
            {
                BoardNode node = nodes[i];
                if (node.position == Vector2.zero && node.forward == Vector2.zero && node.metadata == null)
                {
                    Debug.LogWarning($"Node at index {i} appears to be uninitialized.");
                    return false;
                }
            }

            return true;
        }
    }
}
