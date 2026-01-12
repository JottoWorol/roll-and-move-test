using UnityEngine;

namespace Runtime.Gameplay.Dice
{
    /// <summary>
    ///     MonoBehaviour component representing the visual GameObject for a dice in the scene.
    ///     Managed by the object pool and provides attachment point for interchangeable dice skins.
    /// </summary>
    public class DiceView : MonoBehaviour
    {
        [SerializeField] private Transform skinParent;

        /// <summary>
        ///     Transform where dice skin models are instantiated as children, allowing skin swapping without replacing the view.
        /// </summary>
        public Transform SkinParent => skinParent;

        /// <summary>
        ///     The currently instantiated visual skin GameObject, or null if no skin is attached.
        /// </summary>
        public GameObject CurrentSkin { get; private set; }

        /// <summary>
        ///     Assigns or clears the active skin instance, called during dice creation and when returning to pool.
        /// </summary>
        /// <param name="skin">The skin GameObject to set, or null to clear the current skin reference</param>
        public void SetCurrentSkin(GameObject skin) => CurrentSkin = skin;
    }
}
