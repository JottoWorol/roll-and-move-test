using Runtime.Gameplay;
using Runtime.GameStates.States;

namespace Runtime.GameStates.Controllers
{
    /// <summary>
    ///     Controls the main gameplay state, managing turn-based game flow.
    /// </summary>
    public class GameplayController
    {
        private readonly GameTurnsController _gameTurnsController;
        private readonly MainGameplayState _mainGameplayState;

        public GameplayController(MainGameplayState mainGameplayState, GameTurnsController gameTurnsController)
        {
            _gameTurnsController = gameTurnsController;
            _mainGameplayState = mainGameplayState;
        }

        public void Initialize() => _mainGameplayState.Activated += OnMainGameplayStateActivated;

        private void OnMainGameplayStateActivated()
        {
            _gameTurnsController.SetInitialState();
            StartRollSequence();
        }

        private void StartRollSequence()
        {
            //_gameTurnsController.RollAndMovePlayerAsync().Forget();
        }
    }
}
