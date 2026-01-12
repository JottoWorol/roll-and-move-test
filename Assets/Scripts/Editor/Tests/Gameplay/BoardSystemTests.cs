using NUnit.Framework;
using UnityEngine;
using UnityEditor;
using Runtime.Gameplay.Board;

namespace Editor.Tests.Gameplay
{
    /// <summary>
    /// Test class for Board system components including BoardConfigScriptable and NodePrefabMapping.
    /// </summary>
    public class BoardSystemTests
    {
        private BoardConfigScriptable _testConfig;
        private NodeView _testNodeViewPrefab;

        [SetUp]
        public void Setup()
        {
            // Create test config
            _testConfig = ScriptableObject.CreateInstance<BoardConfigScriptable>();

            // Create test NodeView prefab (contains all visuals inside)
            var nodeViewObject = new GameObject("TestNodeViewPrefab");
            _testNodeViewPrefab = nodeViewObject.AddComponent<NodeView>();
        }

        [TearDown]
        public void Teardown()
        {
            if (_testConfig != null && !AssetDatabase.Contains(_testConfig))
            {
                Object.DestroyImmediate(_testConfig);
            }
            _testConfig = null;

            if (_testNodeViewPrefab != null)
            {
                Object.DestroyImmediate(_testNodeViewPrefab.gameObject);
            }
            _testNodeViewPrefab = null;
        }

        [Test]
        public void BoardConfig_GetMappingForNodeType_ReturnsCorrectMapping()
        {
            // Arrange
            var mappings = new[]
            {
                new NodePrefabMapping { NodeType = NodeType.Regular, NodeViewPrefab = _testNodeViewPrefab },
                new NodePrefabMapping { NodeType = NodeType.Starting, NodeViewPrefab = _testNodeViewPrefab }
            };

            // Use reflection to set the private property
            var propertyInfo = typeof(BoardConfigScriptable).GetProperty("NodePrefabMappings");
            propertyInfo.SetValue(_testConfig, mappings);

            // Act
            var regularMapping = _testConfig.GetMappingForNodeType(NodeType.Regular);
            var startingMapping = _testConfig.GetMappingForNodeType(NodeType.Starting);

            // Assert
            Assert.IsNotNull(regularMapping, "Should return mapping for Regular node type");
            Assert.AreEqual(NodeType.Regular, regularMapping.NodeType);
            Assert.AreEqual(_testNodeViewPrefab, regularMapping.NodeViewPrefab);

            Assert.IsNotNull(startingMapping, "Should return mapping for Starting node type");
            Assert.AreEqual(NodeType.Starting, startingMapping.NodeType);
        }

        [Test]
        public void BoardConfig_GetMappingForNodeType_ReturnsNullForUnmappedType()
        {
            // Arrange
            var mappings = new[]
            {
                new NodePrefabMapping { NodeType = NodeType.Regular, NodeViewPrefab = _testNodeViewPrefab }
            };

            var propertyInfo = typeof(BoardConfigScriptable).GetProperty("NodePrefabMappings");
            propertyInfo.SetValue(_testConfig, mappings);

            // Act
            var specialMapping = _testConfig.GetMappingForNodeType(NodeType.Special);

            // Assert
            Assert.IsNull(specialMapping, "Should return null for unmapped node type");
        }

        [Test]
        public void BoardConfig_GetMappingForNodeType_HandlesEmptyMappings()
        {
            // Arrange - _testConfig has no mappings by default

            // Act
            var result = _testConfig.GetMappingForNodeType(NodeType.Regular);

            // Assert
            Assert.IsNull(result, "Should return null when no mappings are configured");
        }

        [Test]
        public void NodePrefabMapping_StoresTypeAndNodeViewPrefab()
        {
            // Arrange
            var mapping = new NodePrefabMapping
            {
                NodeType = NodeType.Special,
                NodeViewPrefab = _testNodeViewPrefab
            };

            // Assert
            Assert.AreEqual(NodeType.Special, mapping.NodeType);
            Assert.AreEqual(_testNodeViewPrefab, mapping.NodeViewPrefab);
        }

        [Test]
        public void NodeView_ImplementsINodeView()
        {
            // Arrange
            var viewObject = new GameObject("TestNodeView");
            var nodeView = viewObject.AddComponent<NodeView>();

            // Assert
            Assert.IsTrue(nodeView is INodeView, "NodeView should implement INodeView");

            // Cleanup
            Object.DestroyImmediate(viewObject);
        }

        [Test]
        public void Node_StoresNodeTypeCorrectly()
        {
            // Arrange
            var viewObject = new GameObject("TestNodeView");
            var nodeView = viewObject.AddComponent<NodeView>();
            var nodeData = new BoardNode(Vector2.zero, Vector2.one, NodeType.Special);

            // Act
            var node = new Node(nodeView, nodeData);

            // Assert
            Assert.AreEqual(NodeType.Special, node.NodeType);
            Assert.AreEqual(nodeData.position, node.NodeData.position);
            Assert.AreEqual(nodeData.forward, node.NodeData.forward);

            // Cleanup
            Object.DestroyImmediate(viewObject);
        }

        [Test]
        public void Node_ImplementsINode()
        {
            // Arrange
            var viewObject = new GameObject("TestNodeView");
            var nodeView = viewObject.AddComponent<NodeView>();
            var nodeData = new BoardNode(Vector2.zero, Vector2.one, NodeType.Regular);

            // Act
            INode node = new Node(nodeView, nodeData);

            // Assert
            Assert.IsNotNull(node, "Node should implement INode");
            Assert.AreEqual(NodeType.Regular, node.NodeType);

            // Cleanup
            Object.DestroyImmediate(viewObject);
        }
    }
}
