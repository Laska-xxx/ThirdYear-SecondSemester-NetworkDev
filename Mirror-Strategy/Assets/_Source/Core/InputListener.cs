using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Core
{
    public class InputListener : IDisposable
    {
        private GameInput _gameInput;

        private Vector2 _lastPointerPosition;

        public event Action<Vector2> OnClicked;

        public InputListener()
        {
            _gameInput = new GameInput();
        }

        public void Enable()
        {
            _gameInput.Enable();

            _gameInput.Gameplay.Point.performed += OnPoint;
            _gameInput.Gameplay.Click.performed += OnClick;
        }

        public void Disable()
        {
            _gameInput.Disable();

            _gameInput.Gameplay.Point.performed -= OnPoint;
            _gameInput.Gameplay.Click.performed -= OnClick;
        }

        public void Dispose()
        {
            Disable();
        }

        private void OnPoint(InputAction.CallbackContext ctx)
        {
            _lastPointerPosition = ctx.ReadValue<Vector2>();
        }

        private void OnClick(InputAction.CallbackContext ctx)
        {
            OnClicked?.Invoke(_lastPointerPosition);
        }
    }
}
