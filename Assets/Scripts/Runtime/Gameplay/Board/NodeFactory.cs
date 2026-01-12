using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Runtime.Utils;
using UnityEngine;

namespace Runtime.Gameplay.Board
{
    /// <summary>
    ///     Factory for creating node instances with type-specific object pooling.
    ///     Maintains separate pools for each NodeType with configured capacities.
    /// </summary>
    public class NodeFactory
    {
        private readonly BoardConfigScriptable _boardConfig;
        private readonly Transform _boardParent;
        private readonly Dictionary<NodeType, GameObjectPool<NodeView>> _nodeViewPools;
        private bool _isInitialized;

        public NodeFactory(BoardConfigScriptable boardConfig, Transform boardParent)
        {
            _boardConfig = boardConfig;
            _boardParent = boardParent;
            _nodeViewPools = new Dictionary<NodeType, GameObjectPool<NodeView>>();
        }

        /// <summary>
        ///     Asynchronously initializes type-specific pools with configured capacities.
        ///     Pool sizes are determined by GetPoolSizeForType.
        /// </summary>
        /// <exception cref="ArgumentNullException">Thrown when BoardConfig or NodePrefabMappings is null</exception>
        public async UniTask InitializeAsync()
        {
            if (_isInitialized)
            {
                return;
            }

            if (_boardConfig == null || _boardConfig.NodePrefabMappings == null)
            {
                throw new ArgumentNullException(nameof(_boardConfig), "BoardConfig or NodePrefabMappings is null");
            }

            foreach (NodePrefabMapping mapping in _boardConfig.NodePrefabMappings)
            {
                if (mapping.NodeViewPrefab == null)
                {
                    Debug.LogWarning($"NodeView prefab is null for NodeType.{mapping.NodeType}");
                    continue;
                }

                int initialSize = GetPoolSizeForType(mapping.NodeType);

                GameObjectPool<NodeView> pool = new(
                    mapping.NodeViewPrefab,
                    _boardParent);
                await pool.InitializeAsync(initialSize);

                _nodeViewPools[mapping.NodeType] = pool;
            }

            _isInitialized = true;
        }

        private int GetPoolSizeForType(NodeType nodeType) =>
            nodeType switch
            {
                NodeType.Regular => 20,
                NodeType.Starting => 1,
                NodeType.Special => 0,
                _ => 10
            };

        /// <summary>
        ///     Creates a node instance for the specified node type and data.
        /// </summary>
        /// <exception cref="InvalidOperationException">Thrown when factory not initialized or node creation fails</exception>
        public async UniTask<INode> CreateNodeAsync(BoardNode nodeData)
        {
            if (!_isInitialized)
            {
                throw new InvalidOperationException(
                    "NodeFactory.InitializeAsync() must be called before creating nodes");
            }

            if (!_nodeViewPools.TryGetValue(nodeData.nodeType, out GameObjectPool<NodeView> pool))
            {
                throw new InvalidOperationException($"No pool found for NodeType.{nodeData.nodeType}");
            }

            INodeView nodeView = pool.Get();

            if (nodeView == null)
            {
                throw new InvalidOperationException(
                    $"Failed to get NodeView from pool for NodeType.{nodeData.nodeType}");
            }

            INode node = new Node(nodeView, nodeData);
            await node.InitializeAsync();

            return node;
        }

        /// <summary>
        ///     Returns a node instance to the pool for reuse.
        /// </summary>
        public void ReleaseNode(INode node)
        {
            if (node == null)
            {
                return;
            }

            node.Cleanup();

            NodeType nodeType = node.NodeType;
            INodeView view = node.View;

            if (view != null && _nodeViewPools.TryGetValue(nodeType, out GameObjectPool<NodeView> pool))
            {
                NodeView nodeView = view as NodeView;
                if (nodeView != null)
                {
                    pool.Release(nodeView);
                }
            }
        }

        /// <summary>
        ///     Clears all pools and releases resources.
        /// </summary>
        public void Clear()
        {
            foreach (GameObjectPool<NodeView> pool in _nodeViewPools.Values)
            {
                pool.Clear();
            }

            _nodeViewPools.Clear();
            _isInitialized = false;
        }
    }
}
