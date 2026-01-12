using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Runtime.Interfaces;
using UnityEngine;

namespace Runtime
{
    /// <summary>
    ///     Orchestrates the initialization of all game systems in parallel.
    ///     Ensures all systems are properly initialized before gameplay begins.
    /// </summary>
    public class GameSystemsInitializer
    {
        private readonly IEnumerable<IGameSystem> _gameSystems;

        public GameSystemsInitializer(IEnumerable<IGameSystem> gameSystems) =>
            _gameSystems = gameSystems ?? throw new ArgumentNullException(nameof(gameSystems));

        /// <summary>
        ///     Initializes all registered game systems in parallel.
        /// </summary>
        /// <exception cref="Exception">Thrown when any system fails to initialize</exception>
        public async UniTask Run()
        {
            Debug.Log("Starting game systems initialization...");

            try
            {
                List<UniTask> tasks = new();
                foreach (IGameSystem system in _gameSystems)
                {
                    tasks.Add(system.InitializeAsync());
                }

                await UniTask.WhenAll(tasks);
                Debug.Log("All game systems initialized successfully");
            }
            catch (Exception ex)
            {
                Debug.LogError($"Failed to initialize game systems: {ex.Message}");
                Debug.LogException(ex);
                throw;
            }
        }
    }
}
