using System;
using UnityEngine;

namespace Runtime.Gameplay.Board
{
    /// <summary>
    ///     Handles calculation of node positions including scaling and centering.
    /// </summary>
    public class NodesPositionCalculator
    {
        private readonly BoardConfigScriptable _boardConfig;
        private readonly BoardDefinitionScriptable _boardDefinition;

        /// <summary>
        ///     Initializes the calculator with board configuration and definition.
        /// </summary>
        /// <param name="boardConfig">Board configuration containing spacing multiplier</param>
        /// <param name="boardDefinition">Board definition containing node positions</param>
        public NodesPositionCalculator(BoardConfigScriptable boardConfig, BoardDefinitionScriptable boardDefinition)
        {
            _boardConfig = boardConfig ?? throw new ArgumentNullException(nameof(boardConfig));
            _boardDefinition = boardDefinition ?? throw new ArgumentNullException(nameof(boardDefinition));
        }

        /// <summary>
        ///     Calculates all node positions with spacing multiplier applied and centered at origin.
        /// </summary>
        /// <returns>Array of centered positions</returns>
        public Vector2[] CalculateCenteredPositions()
        {
            Vector2[] scaledPositions = CalculateScaledPositions();
            Vector2 centerOffset = CalculateCenterOffset(scaledPositions);
            return ApplyOffsetToPositions(scaledPositions, centerOffset);
        }

        /// <summary>
        ///     Calculates all node positions with spacing multiplier applied.
        /// </summary>
        /// <returns>Array of scaled positions</returns>
        private Vector2[] CalculateScaledPositions()
        {
            if (_boardDefinition.NodeCount == 0)
            {
                return Array.Empty<Vector2>();
            }

            Vector2[] positions = new Vector2[_boardDefinition.NodeCount];
            for (int i = 0; i < _boardDefinition.NodeCount; i++)
            {
                BoardNode node = _boardDefinition.GetNode(i);
                positions[i] = node.position * _boardConfig.NodeSpacingMultiplier;
            }

            return positions;
        }

        /// <summary>
        ///     Calculates the center offset based on average position.
        /// </summary>
        /// <param name="positions">Array of scaled positions</param>
        /// <returns>The center offset vector</returns>
        private Vector2 CalculateCenterOffset(Vector2[] positions)
        {
            if (positions.Length == 0)
            {
                return Vector2.zero;
            }

            Vector2 sum = Vector2.zero;
            foreach (Vector2 position in positions)
            {
                sum += position;
            }

            return sum / positions.Length;
        }

        /// <summary>
        ///     Applies center offset to all positions.
        /// </summary>
        /// <param name="positions">Array of scaled positions</param>
        /// <param name="offset">Offset to subtract from each position</param>
        /// <returns>Array of centered positions</returns>
        private Vector2[] ApplyOffsetToPositions(Vector2[] positions, Vector2 offset)
        {
            if (positions.Length == 0)
            {
                return Array.Empty<Vector2>();
            }

            Vector2[] centeredPositions = new Vector2[positions.Length];
            for (int i = 0; i < positions.Length; i++)
            {
                centeredPositions[i] = positions[i] - offset;
            }

            return centeredPositions;
        }
    }
}
