using System;
using UnityEngine;

namespace Runtime.Gameplay.Board
{
    /// <summary>
    ///     Serializable key-value pair for node metadata.
    ///     This allows for structured metadata that can be easily edited in the Unity inspector
    ///     and serialized to/from JSON.
    /// </summary>
    [Serializable]
    public class NodeMetadataEntry
    {
        [Tooltip("The key/identifier for this metadata entry")]
        public string key;

        [Tooltip("The value associated with this key")]
        public string value;

        /// <summary>
        ///     Constructor for creating a new metadata entry
        /// </summary>
        /// <param name="key">The key/identifier</param>
        /// <param name="value">The associated value</param>
        public NodeMetadataEntry(string key, string value)
        {
            this.key = key;
            this.value = value;
        }

        /// <summary>
        ///     Empty constructor for serialization
        /// </summary>
        public NodeMetadataEntry()
        {
        }
    }
}
