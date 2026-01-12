using UnityEngine;

namespace Runtime.Gameplay.Player
{
    /// <summary>
    ///     Visual representation of the player token on the board.
    ///     Acts as a board game token that can be moved between nodes.
    /// </summary>
    public class PlayerView : MonoBehaviour, IPlayerView
    {
        public Transform PlayerTransform => transform;
    }
}
