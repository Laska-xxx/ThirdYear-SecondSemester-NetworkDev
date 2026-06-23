using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Core
{
    public class InputListener : IDisposable
    {
        private GameInput _gameInput;

        public Vector2 MoveInput { get { return _gameInput != null ? _gameInput.Player.Move.ReadValue<Vector2>() : Vector2.zero; } }
        public Vector2 LookInput { get { return _gameInput != null ? _gameInput.Player.Look.ReadValue<Vector2>() : Vector2.zero; } }

        public event Action OnShootPressed;
        public event Action OnEscPressed;
        public event Action OnJumpPressed;
        public InputListener()
        {
            _gameInput = new GameInput();
        }

        public void Enable()
        {
            _gameInput.Enable();

            _gameInput.Player.Shoot.performed += OnShoot;
            _gameInput.Player.Esc.performed += OnEsc;
            _gameInput.Player.Jump.performed += OnJump;
        }
        public void Disable()
        {
            _gameInput.Disable();

            _gameInput.Player.Shoot.performed -= OnShoot;
            _gameInput.Player.Esc.performed -= OnEsc;
            _gameInput.Player.Jump.performed -= OnJump;

        }
        public void Dispose()
        {
            Disable();
        }

        private void OnShoot(InputAction.CallbackContext ctx)
        {
            OnShootPressed?.Invoke();
        }

        private void OnEsc(InputAction.CallbackContext ctx)
        {
            if (_gameInput.Player.Look.enabled)
            {
                _gameInput.Player.Look.Disable();
                _gameInput.Player.Shoot.Disable();
                _gameInput.Player.Move.Disable();
            }
            else
            {
                _gameInput.Player.Look.Enable();
                _gameInput.Player.Shoot.Enable();
                _gameInput.Player.Move.Enable();
            }

            OnEscPressed?.Invoke();
        }

        private void OnJump(InputAction.CallbackContext ctx)
        {
            OnJumpPressed?.Invoke();
        }
    }
}