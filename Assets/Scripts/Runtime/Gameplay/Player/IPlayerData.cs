namespace Runtime.Gameplay.Player
{
    /// <summary>
    ///     Interface for player data container.
    ///     Holds player view and other player-related data.
    /// </summary>
    public interface IPlayerData
    {
        /// <summary>
        ///     The player view instance
        /// </summary>
        IPlayerView PlayerView { get; }
    }
}
