using Core;
using UnityEngine;

namespace Feature.Player
{
    public class PlayerViewHandler : MonoBehaviour
    {
        [SerializeField] private Transform cameraHolder;

        private float _xRotation;
        private float _targetRotY;
        private bool _isLocal;
        private InputListener _input;

        public void Init(bool isLocal, InputListener input)
        {
            _isLocal = isLocal;
            _input = input;

            if (_isLocal)
            {
                Cursor.lockState = CursorLockMode.Locked;
            }
        }

        private void Update()
        {
            if (_isLocal)
            {
                float mouseX = _input.LookInput.x;
                float mouseY = _input.LookInput.y;

                _xRotation -= mouseY;
                _xRotation = Mathf.Clamp(_xRotation, -90f, 90f);

                cameraHolder.localRotation = Quaternion.Euler(_xRotation, 0f, 0f);
                transform.Rotate(Vector3.up * mouseX);
            }
            else
            {
                Quaternion targetQuery = Quaternion.Euler(0, _targetRotY, 0);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetQuery, Time.deltaTime * 15f);
            }
        }

        public void SetNetworkRotation(float rotY)
        {
            if (!_isLocal) _targetRotY = rotY;
        }
    }
}