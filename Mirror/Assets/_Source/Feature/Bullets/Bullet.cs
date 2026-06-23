using Feature.Player;
using Feature.Teams;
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
        private Team _shooterTeam;

        public void SetPool(BulletPool pool) => _pool = pool;

        [Server]
        public void Init(Vector3 direction, int damage, Team team)
        {
            _damage = damage;
            _shooterTeam = team;

            CancelInvoke();
            Invoke(nameof(ReturnToPool), lifeTime);

            RpcInitialize(direction, damage, team);
        }

        [ClientRpc]
        private void RpcInitialize(Vector3 direction, int damage, Team team)
        {
            _direction = direction;
            _damage = damage;
            _shooterTeam = team;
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

            if (collision.gameObject.TryGetComponent<PlayerHealth>(out var health) && collision.gameObject.TryGetComponent<PlayerTeam>(out var hitTeam))
            {
                if (hitTeam.CurrentTeam != _shooterTeam) 
                {
                    health.TakeDamage(_damage);
                }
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