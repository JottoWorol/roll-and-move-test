using System;
using Cysharp.Threading.Tasks;
using Runtime.DI;
using Runtime.Interfaces;
using UnityEngine;

namespace Runtime.UI
{
    /// <summary>
    ///     Controller for the roll button that handles button interactions.
    /// </summary>
    public class RollButtonController : IRollButtonController, IGameSystem
    {
        private readonly RollButtonView _view;
        private bool _isInteractable = true;

        public RollButtonController(SceneData sceneData)
        {
            if (sceneData == null || sceneData.CanvasView == null || sceneData.CanvasView.RollButtonView == null)
            {
                throw new ArgumentNullException(nameof(sceneData), "SceneData or RollButtonView cannot be null");
            }

            _view = sceneData.CanvasView.RollButtonView;

            if (!_view.Validate())
            {
                throw new ArgumentException("RollButtonView validation failed", nameof(sceneData));
            }
        }

        public UniTask InitializeAsync()
        {
            if (_view.Button != null)
            {
                _view.Button.onClick.AddListener(HandleButtonClick);
            }

            Debug.Log("RollButtonController initialized successfully");
            return UniTask.CompletedTask;
        }

        public event Action OnRollButtonClicked;

        public void SetInteractable(bool interactable)
        {
            _isInteractable = interactable;
            _view.SetInteractable(interactable);
        }

        private void HandleButtonClick()
        {
            if (_isInteractable)
            {
                OnRollButtonClicked?.Invoke();
            }
        }

        public void SetText(string text) => _view.SetText(text);

        public void Cleanup()
        {
            if (_view.Button != null)
            {
                _view.Button.onClick.RemoveListener(HandleButtonClick);
            }
        }
    }
}
