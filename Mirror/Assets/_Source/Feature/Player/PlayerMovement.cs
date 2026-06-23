using Core;
using Mirror;
using UnityEngine;

namespace Feature.Player
{
    [RequireComponent(typeof(Rigidbody))]
    public class PlayerMovement : NetworkBehaviour
    {
        [SerializeField] private float speed = 5f;
        [SerializeField] private float jumpForce = 5f;
        [SerializeField] private LayerMask groundLayer;
        [SerializeField] private Transform groundCheck;

        private Rigidbody _rb;
        private InputListener _input;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
        }

        public void Init(InputListener input)
        {
            _input = input;
            if (enabled)
                _input.OnJumpPressed += Jump;
        }

        private void OnEnable()
        {
            if (_input != null)
                _input.OnJumpPressed += Jump;
        }

        private void OnDisable()
        {
            if (_input != null)
                _input.OnJumpPressed -= Jump;
        }

        private void FixedUpdate()
        {
            if (!isLocalPlayer || _input == null)
                return;

            Vector2 move = _input.MoveInput;
            Vector3 moveDirection = transform.right * move.x + transform.forward * move.y;
            Vector3 velocity = moveDirection * speed;

            _rb.linearVelocity = new Vector3(velocity.x, _rb.linearVelocity.y, velocity.z);
        }

        private void Jump()
        {
            if (IsGrounded())
            {
                _rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            }
        }

        private bool IsGrounded()
        {
            return Physics.CheckSphere(groundCheck.position, 0.2f, groundLayer);
        }
    }
}