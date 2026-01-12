using System;
using UnityEngine;

namespace Runtime.Gameplay.Dice
{
    /// <summary>
    ///     Data structure mapping a single dice face value to its corresponding 3D rotation.
    ///     Used within DiceSkinData to configure how the dice model should be oriented for each possible roll outcome.
    /// </summary>
    [Serializable]
    public class DiceValueRotation
    {
        /// <summary>
        ///     The dice face value (1-6) this rotation represents.
        /// </summary>
        [field: SerializeField]
        public int DiceValue { get; set; } = 1;

        /// <summary>
        ///     Euler angles defining the 3D rotation needed to display this face value on the dice model.
        /// </summary>
        [field: SerializeField]
        public Vector3 Rotation { get; set; } = Vector3.zero;
    }
}
