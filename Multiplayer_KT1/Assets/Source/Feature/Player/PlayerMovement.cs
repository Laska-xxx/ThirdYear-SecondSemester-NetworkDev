using Core;
using Network;
using UnityEngine;

namespace Feature.Player
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerMovement : MonoBehaviour
    {
        private string _id;
        private bool _isLocal;
        private InputListener _input;
        private CharacterController _characterController;

        private Vector3 _targetPosition;
        private const float Speed = 5f;

        public void Init(string id, bool isLocal, InputListener input)
        {
            _id = id;
            _isLocal = isLocal;
            _input = input;

            _characterController = GetComponent<CharacterController>();
            _targetPosition = transform.position;
        }

        private void Update()
        {
            if (_characterController == null || !_characterController.enabled) 
                return;

            if (_isLocal)
            {
                Vector3 moveDir = transform.right * _input.MoveInput.x + transform.forward * _input.MoveInput.y;

                if (!_characterController.isGrounded)
                {
                    moveDir.y -= 9.81f * Time.deltaTime;
                }

                _characterController.Move(moveDir * (Speed * Time.deltaTime));

                ClientInputPacket packet = new()
                {
                    type = "input",
                    id = _id,
                    inputX = moveDir.x,
                    inputZ = moveDir.z,
                    rotY = transform.eulerAngles.y
                };
                NetworkManager.Instance.SendPacket(packet);
            }
            else
            {
                transform.position = Vector3.Lerp(transform.position, _targetPosition, Time.deltaTime * 15f);
            }
        }

        public void SetNetworkPosition(Vector3 pos)
        {
            if (!_isLocal)
            {
                _targetPosition = pos;
            }
            else
            {
                if (Vector3.Distance(transform.position, pos) > 1.5f)
                {
                    _characterController.enabled = false;
                    transform.position = pos;
                    _characterController.enabled = true;
                }
            }
        }
    }
}