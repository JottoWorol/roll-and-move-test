using TMPro;
using UnityEngine;

namespace Runtime.UI
{
    /// <summary>
    ///     View for the score counter UI element.
    /// </summary>
    public class ScoreCounterView : MonoBehaviour
    {
        [field: SerializeField] public TMP_Text ScoreText { get; private set; }

        /// <summary>
        ///     Set the score text
        /// </summary>
        /// <param name="score">Score value to display</param>
        public void SetScore(int score) => ScoreText.SetText($"Points: {score.ToString()}");

        public bool Validate() => ScoreText != null;
    }
}
