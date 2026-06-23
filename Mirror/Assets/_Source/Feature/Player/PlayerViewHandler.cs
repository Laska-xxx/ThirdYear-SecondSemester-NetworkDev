using Core;
using Mirror;
using UnityEngine;

namespace Feature.Player
{
    public class PlayerViewHandler : NetworkBehaviour
    {
        [Header("Sensitivity")]
        [SerializeField] private float lookSensitivity = 2f;
        [SerializeField] private float maxVerticalAngle = 80f;

        [Header("Camera")]
        [SerializeField] private Camera playerCamera;
        [SerializeField] private Transform cameraHolder;

        private InputListener _input;
        private float _verticalRotation;
        private PlayerHealth _health;

        private void Awake()
        {
            _health = GetComponent<PlayerHealth>();
            if (playerCamera != null) playerCamera.enabled = false;
        }

        public void Init(InputListener input) => _input = input;

        public override void OnStartLocalPlayer()
        {
            base.OnStartLocalPlayer();
            Cursor.lockState = CursorLockMode.Locked;

            if (playerCamera != null)
            {
                playerCamera.enabled = true;
                if (!playerCamera.TryGetComponent<AudioListener>(out var listener))
                    listener = playerCamera.gameObject.AddComponent<AudioListener>();
                listener.enabled = true;
            }
        }

        private void Update()
        {
            if (!isLocalPlayer || _input == null || (_health != null && _health.IsDead))
                return;

            Vector2 delta = _input.LookInput * lookSensitivity;
            transform.Rotate(Vector3.up, delta.x);

            _verticalRotation -= delta.y;
            _verticalRotation = Mathf.Clamp(_verticalRotation, -maxVerticalAngle, maxVerticalAngle);
            if (cameraHolder != null)
                cameraHolder.localRotation = Quaternion.Euler(_verticalRotation, 0f, 0f);
        }
    }
}