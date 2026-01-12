using UnityEngine;

namespace Runtime.Gameplay.Dice
{
    /// <summary>
    ///     ScriptableObject defining a dice's visual appearance and rotation mappings for each face value.
    ///     Allows designers to create multiple dice themes without changing code, supporting visual variety in the game.
    /// </summary>
    [CreateAssetMenu(fileName = "DiceSkinData", menuName = "Gameplay/Dice/DiceSkinData", order = 1)]
    public class DiceSkinData : ScriptableObject
    {
        /// <summary>
        ///     The 3D model or visual prefab representing the dice, instantiated as a child of the dice view.
        /// </summary>
        [field: SerializeField]
        public GameObject SkinPrefab { get; private set; }

        /// <summary>
        ///     Mapping of dice face values (1-6) to their corresponding 3D rotation angles.
        ///     Animation systems use this to orient the dice model to show the rolled value.
        /// </summary>
        [field: SerializeField]
        public DiceValueRotation[] ValueRotations { get; private set; } =
        {
            new() { DiceValue = 1, Rotation = Vector3.zero }, new() { DiceValue = 2, Rotation = Vector3.zero },
            new() { DiceValue = 3, Rotation = Vector3.zero }, new() { DiceValue = 4, Rotation = Vector3.zero },
            new() { DiceValue = 5, Rotation = Vector3.zero }, new() { DiceValue = 6, Rotation = Vector3.zero }
        };

        /// <summary>
        ///     Retrieves the quaternion rotation needed to display a specific dice face value.
        ///     Used by animation systems to orient the dice model correctly after a roll.
        /// </summary>
        /// <param name="value">The dice face value (1-6) to get rotation for</param>
        /// <returns>The rotation quaternion, or identity if value is not found in mappings</returns>
        public Quaternion GetRotationForValue(int value)
        {
            if (ValueRotations == null || ValueRotations.Length == 0)
            {
                return Quaternion.identity;
            }

            foreach (DiceValueRotation rotationData in ValueRotations)
            {
                if (rotationData.DiceValue == value)
                {
                    return Quaternion.Euler(rotationData.Rotation);
                }
            }

            return Quaternion.identity;
        }
    }
}
