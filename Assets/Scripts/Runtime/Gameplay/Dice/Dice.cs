using System;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Runtime.Gameplay.Dice
{
    /// <summary>
    ///     Core dice model representing a single dice in the roll-and-move game system.
    ///     Orchestrates value generation, visual representation, and animation playback during dice rolls.
    ///     Manages lifecycle through factory pattern and supports dependency injection of value providers and animations.
    /// </summary>
    public class Dice : IDisposable
    {
        private readonly IDiceAnimation _animation;
        private readonly DiceSkinData _skinData;
        private readonly IDiceValueProvider _valueProvider;
        private readonly DiceView _view;

        /// <summary>
        ///     Constructs a dice instance with injected dependencies for visual representation, value generation, and animation.
        ///     The factory pattern ensures proper component initialization and resource pooling.
        /// </summary>
        /// <param name="view">The visual representation component attached to a GameObject in the scene</param>
        /// <param name="skinData">Configuration for dice appearance and rotation mappings for each face value</param>
        /// <param name="valueProvider">Strategy for generating dice values, allowing different randomization or scripted sequences</param>
        /// <param name="animation">Animation controller for visual feedback during dice rolls</param>
        public Dice(DiceView view, DiceSkinData skinData, IDiceValueProvider valueProvider, IDiceAnimation animation)
        {
            _view = view;
            _skinData = skinData;
            _valueProvider = valueProvider;
            _animation = animation;

            if (_animation != null)
            {
                _animation.OnAnimationCompleted += HandleAnimationCompleted;
            }
        }

        /// <summary>
        ///     Gets the current face value of the dice (1-6), representing the outcome of the last roll.
        /// </summary>
        public int CurrentValue { get; private set; }

        /// <summary>
        ///     Gets whether the dice has completed its initialization and is ready for rolling.
        /// </summary>
        public bool IsInitialized { get; private set; }

        /// <summary>
        ///     Cleans up event subscriptions and destroys the associated GameObject.
        ///     Called by the factory when returning the dice to the pool or during system shutdown.
        /// </summary>
        public void Dispose()
        {
            if (_animation != null)
            {
                _animation.OnAnimationCompleted -= HandleAnimationCompleted;
            }

            if (_view != null && _view.gameObject != null)
            {
                Object.Destroy(_view.gameObject);
            }
        }

        /// <summary>
        ///     Raised when the dice value changes after a roll, notifying game systems of the new value.
        /// </summary>
        public event Action<int> OnValueChanged;

        /// <summary>
        ///     Raised when the dice animation completes, signaling that game flow can continue.
        /// </summary>
        public event Action OnAnimationCompleted;

        /// <summary>
        ///     Validates that the dice is properly configured with all required components and skin instances.
        ///     Called by the factory after construction to ensure the dice is ready for gameplay.
        /// </summary>
        /// <returns>An awaitable task that completes when validation is finished</returns>
        public async UniTask InitializeAsync()
        {
            if (IsInitialized)
            {
                return;
            }

            if (_view == null || _skinData == null)
            {
                Debug.LogError("Dice initialization failed: missing required components");
                return;
            }

            if (_view.CurrentSkin == null)
            {
                Debug.LogError("Dice initialization failed: no skin instantiated");
                return;
            }

            IsInitialized = true;
            await UniTask.Yield();
        }

        /// <summary>
        ///     Executes a dice roll sequence: generates a new value through the provider, plays animation, and updates state.
        ///     This is the primary operation called by gameplay systems when a player's turn requires dice input.
        /// </summary>
        /// <returns>The resulting dice value (1-6) that determines player movement distance or game outcomes</returns>
        public async UniTask<int> RollAsync()
        {
            if (!IsInitialized)
            {
                Debug.LogError("Dice must be initialized before rolling");
                return 0;
            }

            int newValue = await _valueProvider.GetDiceValueAsync();

            if (_animation != null)
            {
                await _animation.PlayAnimationAsync(newValue);
            }

            SetValue(newValue);

            return newValue;
        }

        /// <summary>
        ///     Sets the visibility of the dice's view GameObject in the scene.
        /// </summary>
        /// <param name="isVisible"></param>
        public void SetVisible(bool isVisible)
        {
            if (_view != null)
            {
                _view.gameObject.SetActive(isVisible);
            }
        }

        /// <summary>
        ///     Updates the dice's current face value and notifies observers if changed.
        ///     Enforces valid dice range (1-6) to maintain game rules consistency.
        /// </summary>
        /// <param name="value">The new dice face value to set</param>
        public void SetValue(int value)
        {
            if (value < 1 || value > 6)
            {
                value = Math.Clamp(value, 1, 6);
                Debug.LogWarning($"Dice value {value} is out of range. Clamped to valid range 1-6.");
            }

            int oldValue = CurrentValue;
            CurrentValue = value;

            if (oldValue != CurrentValue)
            {
                OnValueChanged?.Invoke(CurrentValue);
            }
        }

        /// <summary>
        ///     Sets the world position of the dice's view GameObject.
        /// </summary>
        /// <param name="position"></param>
        public void SetPosition(Vector3 position)
        {
            if (_view != null)
            {
                _view.transform.position = position;
            }
        }

        /// <summary>
        ///     Relays animation completion events to external game systems waiting for roll completion.
        /// </summary>
        private void HandleAnimationCompleted() => OnAnimationCompleted?.Invoke();
    }
}
