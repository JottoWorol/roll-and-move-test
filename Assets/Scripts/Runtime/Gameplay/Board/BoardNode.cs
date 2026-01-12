using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Runtime.Gameplay.Board
{
    /// <summary>
    ///     Represents a single node/cell on the board.
    ///     Contains position, orientation, type, and structured metadata for gameplay.
    ///     Uses Vector2 for flat 3D board representation.
    /// </summary>
    [Serializable]
    public struct BoardNode
    {
        /// <summary>
        ///     The world position of this node (X, Z coordinates for flat 3D board).
        /// </summary>
        [Tooltip("The world position of this node (X, Z coordinates for flat 3D board).")]
        public Vector2 position;

        /// <summary>
        ///     The forward direction this node should face (X, Z direction for flat 3D board).
        ///     Used for character orientation when standing on this node.
        /// </summary>
        [Tooltip("The forward direction this node should face (X, Z direction for flat 3D board).")]
        public Vector2 forward;

        /// <summary>
        ///     The type of this node, determining its basic behavior.
        /// </summary>
        [Tooltip("The type of this node, determining its basic behavior.")]
        public NodeType nodeType;

        /// <summary>
        ///     Structured metadata for this node as key-value pairs.
        ///     Allows for extensible node properties without changing the BoardNode structure.
        /// </summary>
        [Tooltip("Structured metadata for this node as key-value pairs.")]
        public NodeMetadataEntry[] metadata;

        /// <summary>
        ///     Constructor for creating a new BoardNode.
        /// </summary>
        /// <param name="position">World position of the node (X, Z coordinates)</param>
        /// <param name="forward">Forward direction of the node (X, Z direction)</param>
        /// <param name="nodeType">Type of the node</param>
        /// <param name="metadata">Optional structured metadata</param>
        public BoardNode(Vector2 position, Vector2 forward, NodeType nodeType = NodeType.Regular,
            NodeMetadataEntry[] metadata = null)
        {
            this.position = position;
            this.forward = forward;
            this.nodeType = nodeType;
            this.metadata = metadata ?? Array.Empty<NodeMetadataEntry>();
        }

        /// <summary>
        ///     Constructor for creating a new BoardNode from Vector3 inputs (converts to Vector2 by ignoring Y).
        /// </summary>
        /// <param name="position">World position of the node (Y component will be ignored)</param>
        /// <param name="forward">Forward direction of the node (Y component will be ignored)</param>
        /// <param name="nodeType">Type of the node</param>
        /// <param name="metadata">Optional structured metadata</param>
        public BoardNode(Vector3 position, Vector3 forward, NodeType nodeType = NodeType.Regular,
            NodeMetadataEntry[] metadata = null)
        {
            this.position = new Vector2(position.x, position.z);
            this.forward = new Vector2(forward.x, forward.z);
            this.nodeType = nodeType;
            this.metadata = metadata ?? Array.Empty<NodeMetadataEntry>();
        }

        /// <summary>
        ///     Legacy constructor for backward compatibility with string metadata.
        ///     Converts string metadata to structured format.
        /// </summary>
        /// <param name="position">World position of the node (X, Z coordinates)</param>
        /// <param name="forward">Forward direction of the node (X, Z direction)</param>
        /// <param name="nodeType">Type of the node</param>
        /// <param name="legacyMetadata">Legacy string metadata to convert</param>
        public BoardNode(Vector2 position, Vector2 forward, NodeType nodeType, string legacyMetadata)
        {
            this.position = position;
            this.forward = forward;
            this.nodeType = nodeType;
            metadata = ParseLegacyMetadata(legacyMetadata);
        }

        /// <summary>
        ///     Legacy constructor for backward compatibility with string metadata and Vector3 inputs.
        /// </summary>
        /// <param name="position">World position of the node (Y component will be ignored)</param>
        /// <param name="forward">Forward direction of the node (Y component will be ignored)</param>
        /// <param name="nodeType">Type of the node</param>
        /// <param name="legacyMetadata">Legacy string metadata to convert</param>
        public BoardNode(Vector3 position, Vector3 forward, NodeType nodeType, string legacyMetadata)
        {
            this.position = new Vector2(position.x, position.z);
            this.forward = new Vector2(forward.x, forward.z);
            this.nodeType = nodeType;
            metadata = ParseLegacyMetadata(legacyMetadata);
        }

        /// <summary>
        ///     Parses legacy string metadata into structured key-value pairs.
        ///     Format: "key1:value1;key2:value2"
        /// </summary>
        /// <param name="legacyMetadata">Legacy metadata string</param>
        /// <returns>Array of parsed metadata entries</returns>
        private static NodeMetadataEntry[] ParseLegacyMetadata(string legacyMetadata)
        {
            if (string.IsNullOrEmpty(legacyMetadata))
            {
                return Array.Empty<NodeMetadataEntry>();
            }

            List<NodeMetadataEntry> entries = new();
            string[] parts = legacyMetadata.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);

            foreach (string part in parts)
            {
                string[] kvp = part.Split(new[] { ':' }, 2);
                if (kvp.Length == 2)
                {
                    entries.Add(new NodeMetadataEntry(kvp[0].Trim(), kvp[1].Trim()));
                }
            }

            return entries.ToArray();
        }

        /// <summary>
        ///     Gets a metadata value by key, returning default if not found.
        /// </summary>
        /// <param name="key">Key to look up</param>
        /// <param name="defaultValue">Default value to return if key not found</param>
        /// <returns>Metadata value or default</returns>
        public string GetMetadataValue(string key, string defaultValue = null)
        {
            if (metadata == null || metadata.Length == 0)
            {
                return defaultValue;
            }

            foreach (NodeMetadataEntry entry in metadata)
            {
                if (entry.key == key)
                {
                    return entry.value;
                }
            }

            return defaultValue;
        }

        /// <summary>
        ///     Checks if a metadata key exists.
        /// </summary>
        /// <param name="key">Key to check</param>
        /// <returns>True if key exists, false otherwise</returns>
        public bool HasMetadataKey(string key)
        {
            if (metadata == null || metadata.Length == 0)
            {
                return false;
            }

            return metadata.Any(entry => entry.key == key);
        }
    }
}
