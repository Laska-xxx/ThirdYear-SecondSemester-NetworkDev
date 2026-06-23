using Core;
using Mirror;
using UnityEngine;

namespace Feature.Player
{
    [RequireComponent(typeof(Rigidbody))]
    public class PlayerMovement : NetworkBehaviour
    {
        [SerializeField] private float speed = 5f;

        private Rigidbody _rb;
        private InputListener _input;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
        }

        public void Init(InputListener input)
        {
            _input = input;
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
    }
}