namespace Runtime.Interfaces
{
    /// <summary>
    ///     Interface for score counter controller
    /// </summary>
    public interface IScoreCounterController
    {
        void SetScoreAnimated(int newScore);
        void SetScoreImmediate(int score);
    }
}
