using System;
using Cysharp.Threading.Tasks;
using Runtime.Gameplay.Board;
using Runtime.Gameplay.Dice;
using Runtime.Gameplay.Player;
using Runtime.Interfaces;
using UnityEngine;

namespace Runtime.Gameplay
{
    /// <summary>
    ///     Manages the turn-based gameplay flow including dice rolling and player movement.
    /// </summary>
    public class GameTurnsController : IGameTurnsController
    {
        private readonly BoardSystem _boardSystem;
        private readonly DiceSystem _diceSystem;
        private readonly PlayerMove _playerMove;

        private INode _currentPlayerNode;
        private int _currentPlayerNodeIndex;

        public GameTurnsController(BoardSystem boardSystem, PlayerMove playerMove, DiceSystem diceSystem)
        {
            _diceSystem = diceSystem;
            _playerMove = playerMove;
            _boardSystem = boardSystem;
        }

        public event Action OnTurnStarted;
        public event Action OnTurnEnded;
        public event Action OnGameStarted;

        public bool IsTurnInProgress { get; private set; }

        /// <summary>
        ///     Executes a complete turn: rolls dice and moves the player accordingly.
        /// </summary>
        public async UniTask RollAndMovePlayerAsync()
        {
            IsTurnInProgress = true;
            OnTurnStarted?.Invoke();

            int rollResult = await _diceSystem.RollAllDiceAsync();
            Debug.Log($"Turn started - dice rolled: {rollResult}");

            await MovePlayerByStepsAsync(rollResult);

            IsTurnInProgress = false;
            OnTurnEnded?.Invoke();
            Debug.Log("Turn ended");
        }

        /// <summary>
        ///     Sets the initial game state, placing the player at the starting node.
        /// </summary>
        public void SetInitialState()
        {
            _currentPlayerNode = _boardSystem.GetNodeWrapped(0);
            _currentPlayerNodeIndex = 0;
            _playerMove.MoveToNodeImmediate(_currentPlayerNode);
            Debug.Log("Game started - player positioned at starting node");
            OnGameStarted?.Invoke();
        }

        private async UniTask MovePlayerByStepsAsync(int steps)
        {
            int count = _boardSystem.GetTotalNodesCount();
            _currentPlayerNodeIndex = ((_currentPlayerNodeIndex + steps) % count + count) % count;
            INode targetNode = _boardSystem.GetNodeWrapped(_currentPlayerNodeIndex);
            await _playerMove.MoveFromToAsync(_currentPlayerNode, targetNode);
            _currentPlayerNode = targetNode;
        }
    }
}
