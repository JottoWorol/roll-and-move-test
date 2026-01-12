using Cysharp.Threading.Tasks;

namespace Runtime.Interfaces
{
    /// <summary>
    ///     Interface for game systems that participate in the game's initialization phase.
    ///     All game systems should implement this interface to allow uniform initialization.
    /// </summary>
    public interface IGameSystem
    {
        /// <summary>
        ///     Initialize the game system asynchronously.
        ///     Systems may have dependencies on other systems that should be managed by
        ///     the initialization coordinator to ensure proper ordering.
        /// </summary>
        /// <returns>Task that completes when initialization is finished</returns>
        UniTask InitializeAsync();
    }
}
