using Cysharp.Threading.Tasks;
using Runtime.GameStates.States;

namespace Runtime.GameStates.Controllers
{
    /// <summary>
    ///     Controls the pre-gameplay state, handling game systems initialization.
    ///     Transitions to main gameplay state once all systems are ready.
    /// </summary>
    public class PreGameplayController
    {
        private readonly GameStateController _gameStateController;
        private readonly GameSystemsInitializer _gameSystemsInitializer;
        private readonly MainGameplayState _mainGameplayState;
        private readonly PreGameplayState _state;

        public PreGameplayController(PreGameplayState state, MainGameplayState mainGameplayState,
            GameStateController gameStateController, GameSystemsInitializer gameSystemsInitializer)
        {
            _gameStateController = gameStateController;
            _mainGameplayState = mainGameplayState;
            _gameSystemsInitializer = gameSystemsInitializer;
            _state = state;
        }

        public void Initialize() => _state.Activated += OnPreGameplayActivated;

        private void OnPreGameplayActivated() => _gameSystemsInitializer.Run().ContinueWith(OnInitialized).Forget();

        private void OnInitialized() => _gameStateController.ChangeState(_mainGameplayState);
    }
}
