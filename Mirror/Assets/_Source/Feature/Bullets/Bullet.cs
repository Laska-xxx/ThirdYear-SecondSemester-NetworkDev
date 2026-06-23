using Feature.Player;
using Mirror;
using UnityEngine;

namespace Feature.Bullets
{
    public class Bullet : NetworkBehaviour
    {
        [SerializeField] private float speed = 10f;
        [SerializeField] private float lifeTime = 3f;
        private Vector3 _direction; 
        private BulletPool _pool;
        private int _damage;

        public void SetPool(BulletPool pool) => _pool = pool;

        [Server]
        public void Init(Vector3 direction, int damage)
        {
            _damage = damage;

            CancelInvoke();
            Invoke(nameof(ReturnToPool), lifeTime);

            RpcInitialize(direction, damage);
        }

        [ClientRpc]
        private void RpcInitialize(Vector3 direction, int damage)
        {
            _direction = direction;
            _damage = damage;
        }

        private void Update()
        {
            if (_direction != Vector3.zero)
            {
                transform.position += _direction * speed * Time.deltaTime;
            }
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (!isServer)
                return;

            if (collision.gameObject.TryGetComponent<PlayerHealth>(out var health))
            {
                health.TakeDamage(_damage);
            }

            ReturnToPool();
        }

        [Server]
        private void ReturnToPool()
        {
            CancelInvoke();
            _direction = Vector3.zero;

            if (_pool != null)
            {
                _pool.ReturnBullet(this);
            }
            else
            {
                NetworkServer.Destroy(gameObject);
            }
        }
    }
}