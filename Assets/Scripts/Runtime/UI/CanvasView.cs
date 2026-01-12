using UnityEngine;

namespace Runtime.UI
{
    /// <summary>
    ///     Main canvas view that holds references to all UI elements.
    /// </summary>
    public class CanvasView : MonoBehaviour
    {
        [field: SerializeField] public RollButtonView RollButtonView { get; private set; }
        [field: SerializeField] public ScoreCounterView ScoreCounterView { get; private set; }

        private void Reset()
        {
            // Auto-find child components if not assigned
            if (RollButtonView == null)
            {
                RollButtonView = GetComponentInChildren<RollButtonView>();
            }

            if (ScoreCounterView == null)
            {
                ScoreCounterView = GetComponentInChildren<ScoreCounterView>();
            }
        }

        public bool Validate() => RollButtonView != null && ScoreCounterView != null;
    }
}
