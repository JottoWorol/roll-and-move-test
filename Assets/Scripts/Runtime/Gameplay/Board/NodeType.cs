namespace Runtime.Gameplay.Board
{
    /// <summary>
    ///     Enum defining different types of board nodes.
    ///     This allows for different gameplay behaviors based on node type.
    /// </summary>
    public enum NodeType
    {
        /// <summary>
        ///     Regular node with standard behavior
        /// </summary>
        Regular = 0,

        /// <summary>
        ///     Starting node - typically where players begin
        /// </summary>
        Starting = 1,

        /// <summary>
        ///     Special node with custom behavior defined by metadata
        /// </summary>
        Special = 2
    }
}
