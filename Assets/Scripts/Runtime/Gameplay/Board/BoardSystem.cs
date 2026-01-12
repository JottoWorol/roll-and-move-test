using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Runtime.Interfaces;
using UnityEngine;

namespace Runtime.Gameplay.Board
{
    /// <summary>
    ///     Manages the game board including node creation and retrieval.
    /// </summary>
    public class BoardSystem : IGameSystem
    {
        private readonly BoardInstantiator _boardInstantiator;
        private List<INode> _nodes;

        public BoardSystem(BoardInstantiator boardInstantiator) => _boardInstantiator =
            boardInstantiator ?? throw new ArgumentNullException(nameof(boardInstantiator));

        public async UniTask InitializeAsync()
        {
            _nodes = await _boardInstantiator.CreateBoardAsync();

            if (_nodes == null || _nodes.Count == 0)
            {
                throw new InvalidOperationException("BoardSystem: Failed to create board - no nodes were created");
            }

            Debug.Log($"BoardSystem initialized with {_nodes.Count} nodes");
        }

        public int GetTotalNodesCount() => _nodes?.Count ?? 0;

        /// <summary>
        ///     Gets the node at the specified index, wrapping around if the index is out of bounds.
        /// </summary>
        public INode GetNodeWrapped(int index)
        {
            if (_nodes == null || _nodes.Count == 0)
            {
                return null;
            }

            int wrappedIndex = (index % _nodes.Count + _nodes.Count) % _nodes.Count;
            return _nodes[wrappedIndex];
        }
    }
}
