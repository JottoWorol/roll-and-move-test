using NUnit.Framework;
using UnityEngine;
using UnityEditor;
using Runtime.Gameplay.Board;

namespace Editor.Tests.Gameplay
{
    /// <summary>
    /// Test class for BoardDefinitionScriptable functionality.
    /// Uses Unity Test Framework for proper unit testing.
    /// </summary>
    public class BoardDefinitionTests
    {
        private BoardDefinitionScriptable _testBoard;

        [SetUp]
        public void Setup()
        {
            // Load the test board definition
            _testBoard = Resources.Load<BoardDefinitionScriptable>("BoardDefinitions/BoardDefinitionTest");

            // If the test board doesn't exist, create a minimal one for testing
            if (_testBoard == null)
            {
                _testBoard = ScriptableObject.CreateInstance<BoardDefinitionScriptable>();
                _testBoard.nodes.Add(new BoardNode(new Vector2(0, 0), new Vector2(0, 1), NodeType.Starting,
                    new[] { new NodeMetadataEntry("description", "Start") }));
                _testBoard.nodes.Add(new BoardNode(new Vector2(1, 0), new Vector2(0, 1), NodeType.Regular));
                _testBoard.nodes.Add(new BoardNode(new Vector2(1, 1), new Vector2(-1, 0), NodeType.Special,
                    new[] { new NodeMetadataEntry("points", "50") }));
            }
        }

        [TearDown]
        public void Teardown()
        {
            // Clean up if we created a test instance
            if (_testBoard != null && !AssetDatabase.Contains(_testBoard))
            {
                Object.DestroyImmediate(_testBoard);
            }
            _testBoard = null;
        }

        [Test]
        public void BoardDefinition_Validation_PassesForValidBoard()
        {
            // Arrange
            bool isValid = _testBoard.Validate();

            // Assert
            Assert.IsTrue(isValid, "Valid board definition should pass validation");
        }

        [Test]
        public void BoardDefinition_NodeCount_ReturnsCorrectCount()
        {
            // Arrange
            int expectedCount = _testBoard.nodes.Count;

            // Act
            int actualCount = _testBoard.NodeCount;

            // Assert
            Assert.AreEqual(expectedCount, actualCount, "NodeCount should match the actual number of nodes");
        }

        [Test]
        public void BoardDefinition_GetNode_ReturnsCorrectNode()
        {
            // Arrange
            var expectedNode = _testBoard.nodes[0];

            // Act
            var actualNode = _testBoard.GetNode(0);

            // Assert
            Assert.AreEqual(expectedNode.position, actualNode.position, "Position should match");
            Assert.AreEqual(expectedNode.forward, actualNode.forward, "Forward should match");
            Assert.AreEqual(expectedNode.metadata, actualNode.metadata, "Metadata should match");
        }

        [Test]
        public void BoardDefinition_GetNode_ThrowsExceptionForInvalidIndex()
        {
            // Arrange
            int invalidIndex = _testBoard.NodeCount + 1;

            // Act & Assert
            Assert.Throws<System.ArgumentOutOfRangeException>(() => _testBoard.GetNode(invalidIndex));
        }

        [Test]
        public void BoardDefinition_GetNodeWrapped_ReturnsCorrectWrappedNode()
        {
            // Arrange
            int testIndex = _testBoard.NodeCount + 2;
            int expectedWrappedIndex = testIndex % _testBoard.NodeCount;
            var expectedNode = _testBoard.nodes[expectedWrappedIndex];

            // Act
            var actualNode = _testBoard.GetNodeWrapped(testIndex);

            // Assert
            Assert.AreEqual(expectedNode.position, actualNode.position, "Wrapped position should match expected node");
        }

        [Test]
        public void BoardDefinition_GetNodeWrapped_HandlesNegativeIndices()
        {
            // Arrange
            int negativeIndex = -1;
            int expectedWrappedIndex = _testBoard.NodeCount - 1;
            var expectedNode = _testBoard.nodes[expectedWrappedIndex];

            // Act
            var actualNode = _testBoard.GetNodeWrapped(negativeIndex);

            // Assert
            Assert.AreEqual(expectedNode.position, actualNode.position, "Negative index should wrap correctly");
        }

        [Test]
        public void BoardDefinition_GetNodeWrapped_ThrowsExceptionForEmptyBoard()
        {
            // Arrange
            var emptyBoard = ScriptableObject.CreateInstance<BoardDefinitionScriptable>();

            // Act & Assert
            Assert.Throws<System.InvalidOperationException>(() => emptyBoard.GetNodeWrapped(0));

            // Cleanup
            Object.DestroyImmediate(emptyBoard);
        }

        [Test]
        public void BoardNode_Constructor_ConvertsVector3ToVector2Correctly()
        {
            // Arrange
            Vector3 position3D = new Vector3(1, 2, 3);
            Vector3 forward3D = new Vector3(0, 1, 0);

            // Act
            var node = new BoardNode(position3D, forward3D);

            // Assert
            Assert.AreEqual(new Vector2(1, 3), node.position, "Position should use X and Z components");
            Assert.AreEqual(new Vector2(0, 0), node.forward, "Forward should use X and Z components");
            Assert.AreEqual(NodeType.Regular, node.nodeType, "Default node type should be Regular");
        }

        [Test]
        public void BoardNode_MetadataAccess_WorksCorrectly()
        {
            // Arrange
            var metadata = new[] {
                new NodeMetadataEntry("bonus", "100"),
                new NodeMetadataEntry("effect", "teleport")
            };
            var node = new BoardNode(Vector2.zero, Vector2.one, NodeType.Special, metadata);

            // Act & Assert
            Assert.AreEqual("100", node.GetMetadataValue("bonus"));
            Assert.AreEqual("teleport", node.GetMetadataValue("effect"));
            Assert.IsNull(node.GetMetadataValue("nonexistent"));
            Assert.IsTrue(node.HasMetadataKey("bonus"));
            Assert.IsFalse(node.HasMetadataKey("nonexistent"));
        }

        [Test]
        public void BoardNode_LegacyConstructor_ConvertsStringMetadata()
        {
            // Arrange
            string legacyMetadata = "bonus:50;effect:heal";

            // Act
            var node = new BoardNode(Vector2.zero, Vector2.one, NodeType.Special, legacyMetadata);

            // Assert
            Assert.AreEqual("50", node.GetMetadataValue("bonus"));
            Assert.AreEqual("heal", node.GetMetadataValue("effect"));
            Assert.AreEqual(NodeType.Special, node.nodeType);
        }

        [Test]
        public void BoardDefinition_NodeTypes_ArePreserved()
        {
            // Arrange
            var startingNode = _testBoard.nodes[0];
            var regularNode = _testBoard.nodes[1];
            var specialBode = _testBoard.nodes[2];

            // Act & Assert
            Assert.AreEqual(NodeType.Starting, startingNode.nodeType);
            Assert.AreEqual(NodeType.Regular, regularNode.nodeType);
            Assert.AreEqual(NodeType.Special, specialBode.nodeType);
        }

        [Test]
        public void BoardNode_JSONSerialization_WorksCorrectly()
        {
            // Arrange
            var metadata = new[] {
                new NodeMetadataEntry("bonus", "100"),
                new NodeMetadataEntry("effect", "teleport")
            };
            var node = new BoardNode(new Vector2(1, 2), new Vector2(0, 1), NodeType.Special, metadata);

            // Act - Serialize to JSON
            string json = JsonUtility.ToJson(node);

            // Assert - Verify JSON contains expected data
            Assert.IsNotNull(json);
            Assert.IsTrue(json.Contains("100"));
            Assert.IsTrue(json.Contains("teleport"));
            Assert.IsTrue(json.Contains("bonus"));

            // Act - Deserialize from JSON
            var deserializedNode = JsonUtility.FromJson<BoardNode>(json);

            // Assert - Verify deserialized data matches original
            Assert.AreEqual(node.position, deserializedNode.position);
            Assert.AreEqual(node.forward, deserializedNode.forward);
            Assert.AreEqual(node.nodeType, deserializedNode.nodeType);
            Assert.AreEqual("100", deserializedNode.GetMetadataValue("bonus"));
            Assert.AreEqual("teleport", deserializedNode.GetMetadataValue("effect"));
        }
    }
}
