using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Runtime.Gameplay.Dice
{
    /// <summary>
    ///     Standard implementation providing uniformly distributed random dice values for fair gameplay.
    ///     Uses Unity's Random system to ensure each face has equal probability, maintaining game balance.
    /// </summary>
    public class RandomFairValueProvider : IDiceValueProvider
    {
        private readonly int _maxValue;
        private readonly int _minValue;

        /// <summary>
        ///     Initializes the provider with a configurable value range, defaulting to standard six-sided dice (1-6).
        /// </summary>
        /// <param name="minValue">The minimum inclusive value the dice can roll</param>
        /// <param name="maxValue">The maximum inclusive value the dice can roll</param>
        public RandomFairValueProvider(int minValue = 1, int maxValue = 6)
        {
            _minValue = minValue;
            _maxValue = maxValue;
        }

        /// <summary>
        ///     Generates a random value within the configured range using uniform distribution.
        ///     Ensures fair probability for each outcome to maintain balanced gameplay mechanics.
        /// </summary>
        /// <returns>An immediately completed task containing the randomly generated dice value</returns>
        public UniTask<int> GetDiceValueAsync()
        {
            int value = Random.Range(_minValue, _maxValue + 1);
            return UniTask.FromResult(value);
        }
    }
}
