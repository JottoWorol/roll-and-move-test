using System;
using Cysharp.Threading.Tasks;

namespace Runtime.Interfaces
{
    /// <summary>
    ///     Interface for game turns controller to avoid direct dependencies
    /// </summary>
    public interface IGameTurnsController
    {
        bool IsTurnInProgress { get; }
        event Action OnTurnStarted;
        event Action OnTurnEnded;
        event Action OnGameStarted;
        UniTask RollAndMovePlayerAsync();
    }
}
