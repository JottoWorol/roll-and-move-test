using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Runtime.UI
{
    /// <summary>
    ///     View for the roll button UI element.
    /// </summary>
    public class RollButtonView : MonoBehaviour
    {
        [field: SerializeField] public Button Button { get; private set; }
        [field: SerializeField] public TMP_Text ButtonText { get; private set; }

        /// <summary>
        ///     Set button interactivity
        /// </summary>
        /// <param name="interactable">Whether button should be interactable</param>
        public void SetInteractable(bool interactable) => Button.interactable = interactable;

        /// <summary>
        ///     Set button text
        /// </summary>
        /// <param name="text">Text to display</param>
        public void SetText(string text) => ButtonText.SetText(text);

        public bool Validate() => Button != null && ButtonText != null;
    }
}
