using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Runtime.Gameplay.Board
{
    /// <summary>
    ///     Core node model representing a single board node in the roll-and-move game system.
    ///     Manages the node's type, position, orientation, and visual representation.
    ///     Stores runtime data and logic, while delegating visual management to INodeView.
    /// </summary>
    public class Node : INode
    {
        private readonly BoardNode _nodeData;

        /// <summary>
        ///     Constructs a node instance with injected dependencies for visual representation.
        ///     The factory pattern ensures proper component initialization and resource pooling.
        /// </summary>
        /// <param name="view">The visual representation component with all visuals already inside</param>
        /// <param name="nodeData">Data structure containing position, orientation, type, and metadata</param>
        public Node(INodeView view, BoardNode nodeData)
        {
            View = view;
            _nodeData = nodeData;
        }

        /// <summary>
        ///     Gets the node's data structure containing position, forward direction, and metadata.
        /// </summary>
        public BoardNode NodeData => _nodeData;

        /// <summary>
        ///     Gets whether the node has completed its initialization and is ready for use.
        /// </summary>
        public bool IsInitialized { get; private set; }

        /// <summary>
        ///     Gets the node type, allowing game orchestration systems to query node properties for scoring and behavior.
        /// </summary>
        public NodeType NodeType => _nodeData.nodeType;

        public Vector3 GetTokenPlacementPosition() => View.TokenPlacementPoint.position;

        /// <summary>
        ///     Gets the view component for this node.
        /// </summary>
        public INodeView View { get; }

        /// <summary>
        ///     Gets or sets the next node in the board sequence.
        /// </summary>
        public INode NextNode { get; set; }

        /// <summary>
        ///     Validates that the node is properly configured with all required components.
        ///     Called by the factory after construction to ensure the node is ready for gameplay.
        /// </summary>
        /// <returns>An awaitable task that completes when validation is finished</returns>
        public UniTask InitializeAsync()
        {
            if (IsInitialized)
            {
                return UniTask.CompletedTask;
            }

            if (View == null)
            {
                Debug.LogError("Node initialization failed: view is null");
                return UniTask.CompletedTask;
            }

            IsInitialized = true;
            return UniTask.CompletedTask;
        }

        /// <summary>
        ///     Cleans up visual resources and resets state for pool reuse.
        ///     Does NOT destroy the GameObject - that's handled by the pool.
        /// </summary>
        public void Cleanup() => IsInitialized = false;

        /// <summary>
        ///     Disposes the node and destroys the GameObject.
        ///     Only called when permanently destroying the node outside of pooling.
        /// </summary>
        public void Dispose()
        {
            Cleanup();
            if (View != null)
            {
                View.Destroy();
            }
        }
    }
}
