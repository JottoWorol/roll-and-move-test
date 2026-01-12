using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Runtime.DI;
using UnityEngine;

namespace Runtime.Gameplay.Board
{
    /// <summary>
    ///     Handles board-level instantiation logic including positioning and centering.
    ///     Uses NodeFactory to create individual nodes.
    /// </summary>
    public class BoardInstantiator
    {
        private readonly List<INode> _activeNodes = new();
        private readonly BoardDefinitionScriptable _boardDefinition;
        private readonly NodeFactory _nodeFactory;
        private readonly NodesPositionCalculator _positionCalculator;

        /// <summary>
        ///     Initializes the instantiator with factory and configuration.
        /// </summary>
        /// <exception cref="ArgumentNullException">Thrown when required dependencies are null</exception>
        /// <exception cref="InvalidOperationException">Thrown when BoardSceneView validation fails</exception>
        public BoardInstantiator(AssetData assetData, SceneData sceneData)
        {
            if (assetData == null || assetData.BoardConfig == null || assetData.BoardDefinition == null)
            {
                throw new ArgumentNullException(nameof(assetData), "AssetData or internal property is null");
            }

            if (sceneData == null || sceneData.BoardSceneView == null)
            {
                throw new ArgumentNullException(nameof(sceneData), "SceneData or BoardSceneView is null");
            }

            if (!sceneData.BoardSceneView.Validate())
            {
                throw new InvalidOperationException("BoardSceneView validation failed");
            }

            BoardConfigScriptable boardConfig = assetData.BoardConfig;
            _boardDefinition = assetData.BoardDefinition;
            BoardSceneView boardSceneView = sceneData.BoardSceneView;

            Transform boardParent = boardSceneView.BoardParentTransform;
            _nodeFactory = new NodeFactory(boardConfig, boardParent);
            _positionCalculator = new NodesPositionCalculator(boardConfig, _boardDefinition);
        }

        /// <summary>
        ///     Creates and instantiates the complete board based on the board definition.
        ///     Initializes the node factory and creates nodes positioned according to the definition, centered at origin.
        /// </summary>
        /// <returns>A list of initialized nodes ready for gameplay</returns>
        /// <exception cref="InvalidOperationException">Thrown when board creation fails</exception>
        public async UniTask<List<INode>> CreateBoardAsync()
        {
            if (!_boardDefinition.Validate())
            {
                throw new InvalidOperationException("Invalid board definition");
            }

            await _nodeFactory.InitializeAsync();

            Vector2[] centeredPositions = _positionCalculator.CalculateCenteredPositions();

            UniTask<INode>[] nodeTasks = new UniTask<INode>[_boardDefinition.NodeCount];
            for (int i = 0; i < _boardDefinition.NodeCount; i++)
            {
                BoardNode nodeData = _boardDefinition.GetNode(i);
                nodeTasks[i] = CreateAndPlaceNodeAsync(nodeData, centeredPositions[i]);
            }

            INode[] createdNodes;
            try
            {
                createdNodes = await UniTask.WhenAll(nodeTasks);
            }
            catch (Exception ex)
            {
                Debug.LogError($"Error creating board nodes: {ex.Message}");

                foreach (UniTask<INode> nodeTask in nodeTasks)
                {
                    try
                    {
                        INode node = await nodeTask;
                        if (node != null)
                        {
                            _activeNodes.Add(node);
                        }
                    }
                    catch
                    {
                        // Ignore individual node creation errors during cleanup
                    }
                }

                CleanupPartialNodes();
                throw new InvalidOperationException("Failed to create board nodes", ex);
            }

            List<INode> nodes = new();
            for (int i = 0; i < createdNodes.Length; i++)
            {
                if (createdNodes[i] != null)
                {
                    nodes.Add(createdNodes[i]);
                    _activeNodes.Add(createdNodes[i]);
                }
                else
                {
                    Debug.LogError($"Failed to create node at index {i}");
                }
            }

            if (nodes.Count < _boardDefinition.NodeCount)
            {
                Debug.LogError($"Board creation incomplete: {nodes.Count}/{_boardDefinition.NodeCount} nodes created");
                foreach (INode node in nodes)
                {
                    _nodeFactory.ReleaseNode(node);
                }

                _activeNodes.Clear();
                throw new InvalidOperationException(
                    $"Board creation incomplete: {nodes.Count}/{_boardDefinition.NodeCount} nodes created");
            }

            for (int i = 0; i < nodes.Count; i++)
            {
                nodes[i].NextNode = nodes[(i + 1) % nodes.Count];
            }

            return nodes;
        }

        private async UniTask<INode> CreateAndPlaceNodeAsync(BoardNode nodeData, Vector2 centeredPosition)
        {
            INode node = await _nodeFactory.CreateNodeAsync(nodeData);

            Vector3 worldPosition = new(centeredPosition.x, 0, centeredPosition.y);

            Quaternion rotation;
            if (nodeData.forward != Vector2.zero)
            {
                Vector3 forward3D = new Vector3(nodeData.forward.x, 0, nodeData.forward.y).normalized;
                rotation = Quaternion.LookRotation(forward3D);
            }
            else
            {
                rotation = Quaternion.identity;
            }

            node.View.SetTransform(worldPosition, rotation);
            return node;
        }

        private void CleanupPartialNodes()
        {
            if (_activeNodes.Count > 0)
            {
                for (int i = _activeNodes.Count - 1; i >= 0; i--)
                {
                    _nodeFactory.ReleaseNode(_activeNodes[i]);
                }

                _activeNodes.Clear();
            }
        }
    }
}
