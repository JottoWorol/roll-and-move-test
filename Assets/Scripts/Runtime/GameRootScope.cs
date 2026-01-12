using Runtime.DI;
using Runtime.Gameplay;
using Runtime.Gameplay.Board;
using Runtime.Gameplay.Dice;
using Runtime.Gameplay.Player;
using Runtime.Gameplay.Score;
using Runtime.GameStates;
using Runtime.GameStates.Controllers;
using Runtime.GameStates.States;
using Runtime.Interfaces;
using Runtime.UI;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Runtime
{
    /// <summary>
    ///     Root dependency injection scope for the game.
    ///     Configures and registers all game systems, controllers, and services.
    /// </summary>
    public class GameRootScope : LifetimeScope
    {
        [SerializeField] private AssetData assetData;
        [SerializeField] private SceneData sceneData;

        protected override void Configure(IContainerBuilder builder)
        {
            builder.RegisterInstance(assetData).AsSelf().AsImplementedInterfaces();
            builder.RegisterInstance(sceneData).AsSelf().AsImplementedInterfaces();

            //Dice system
            builder.Register<DiceFactory>(Lifetime.Scoped).AsSelf().AsImplementedInterfaces();
            builder.Register<DiceSystem>(Lifetime.Scoped).AsSelf().As<IGameSystem>();

            //Board
            builder.Register<BoardInstantiator>(Lifetime.Scoped).AsSelf();
            builder.Register<BoardSystem>(Lifetime.Scoped).AsSelf().As<IGameSystem>();

            //Player
            builder.Register<PlayerFactory>(Lifetime.Scoped).AsSelf().AsImplementedInterfaces();
            builder.Register<PlayerMove>(Lifetime.Scoped).AsSelf().AsImplementedInterfaces();
            builder.Register<PlayerSystem>(Lifetime.Scoped).AsSelf().As<IGameSystem>();

            //Score
            builder.Register<ScoreSystem>(Lifetime.Scoped).AsSelf().As<IScoreSystem>().As<IGameSystem>();

            //Game turns
            builder.Register<GameTurnsController>(Lifetime.Scoped).AsSelf().As<IGameTurnsController>();

            //UI
            builder.Register<ScoreCounterController>(Lifetime.Scoped).AsSelf().AsImplementedInterfaces();
            builder.Register<RollButtonController>(Lifetime.Scoped).AsSelf().AsImplementedInterfaces();

            //Control and data bindings
            builder.Register<RollTrigger>(Lifetime.Scoped).AsSelf().As<IGameSystem>();
            builder.Register<ScoreCounterUpdater>(Lifetime.Scoped).AsSelf().As<IGameSystem>();

            builder.Register<GameSystemsInitializer>(Lifetime.Scoped).AsSelf();

            //States
            builder.Register<GameStateController>(Lifetime.Scoped).AsSelf().AsImplementedInterfaces();
            builder.Register<PreGameplayState>(Lifetime.Scoped).AsSelf();
            builder.Register<MainGameplayState>(Lifetime.Scoped).AsSelf();
            builder.Register<PreGameplayController>(Lifetime.Scoped).AsSelf();
            builder.Register<GameplayController>(Lifetime.Scoped).AsSelf();

            builder.RegisterEntryPoint<GameEntryPoint>();
        }
    }
}
