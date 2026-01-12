using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Runtime.Gameplay.Board
{
    /// <summary>
    ///     Interface for a node model containing runtime data and logic.
    ///     Manages node type, data, and lifecycle.
    /// </summary>
    public interface INode : IDisposable
    {
        /// <summary>
        ///     Gets the node type for game orchestration.
        /// </summary>
        NodeType NodeType { get; }

        /// <summary>
        ///     Gets the view component for this node.
        /// </summary>
        INodeView View { get; }

        /// <summary>
        ///     Gets or sets the next node in the board sequence.
        /// </summary>
        INode NextNode { get; set; }

        Vector3 GetTokenPlacementPosition();

        /// <summary>
        ///     Validates that the node is properly configured with all required components.
        /// </summary>
        /// <returns>An awaitable task that completes when validation is finished</returns>
        UniTask InitializeAsync();

        /// <summary>
        ///     Cleans up visual resources and resets state for pool reuse.
        /// </summary>
        void Cleanup();
    }
}
