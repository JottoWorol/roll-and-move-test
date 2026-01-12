using System;

namespace Runtime.Interfaces
{
    /// <summary>
    ///     Interface for score system to avoid direct dependencies
    /// </summary>
    public interface IScoreSystem
    {
        int CurrentScore { get; }
        event Action<int> OnScoreChanged;
    }
}
