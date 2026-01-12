using Cysharp.Threading.Tasks;

namespace Runtime.Gameplay.Dice
{
    /// <summary>
    ///     Contract for dice value generation strategies, enabling different sources (random, scripted, networked) to be
    ///     injected.
    ///     Allows the game to use fair randomization in normal play, predetermined sequences for tutorials, or
    ///     server-authoritative values for multiplayer.
    /// </summary>
    public interface IDiceValueProvider
    {
        /// <summary>
        ///     Generates the next dice value to be used in a roll.
        ///     May involve randomization, predetermined sequences, network calls, or any other value determination logic.
        /// </summary>
        /// <returns>An awaitable task containing the dice value (typically 1-6)</returns>
        UniTask<int> GetDiceValueAsync();
    }
}
