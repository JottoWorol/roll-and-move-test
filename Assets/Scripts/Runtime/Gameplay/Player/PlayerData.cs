namespace Runtime.Gameplay.Player
{
    /// <summary>
    ///     Implementation of IPlayerData that holds player view and related data.
    /// </summary>
    public class PlayerData : IPlayerData
    {
        /// <summary>
        ///     Constructor
        /// </summary>
        /// <param name="playerView">Player view to hold</param>
        public PlayerData(IPlayerView playerView) => PlayerView = playerView;

        /// <summary>
        ///     The player view instance
        /// </summary>
        public IPlayerView PlayerView { get; }
    }
}
