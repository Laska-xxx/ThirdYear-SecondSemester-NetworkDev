using Feature.Player;
using Network;
using UnityEngine;

namespace Feature.Bullets
{
    public class Bullet : MonoBehaviour
    {
        [SerializeField] private float speed = 20f;
        [SerializeField] private float lifeTime = 3f;

        private bool _isLocalOwner;
        private float _currentLifeTime;
        private BulletPool _pool;

        public void SetupPool(BulletPool pool)
        {
            _pool = pool;
        }

        public void Launch(bool isLocalOwner)
        {
            _isLocalOwner = isLocalOwner;
            _currentLifeTime = lifeTime;
            gameObject.SetActive(true);
        }

        private void Update()
        {
            transform.Translate(Vector3.forward * (speed * Time.deltaTime));

            _currentLifeTime -= Time.deltaTime;

            if (_currentLifeTime <= 0)
            {
                ReturnToPool();
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (_isLocalOwner)
            {
                PlayerHealth targetHealth = other.GetComponent<PlayerHealth>();

                if (targetHealth != null && !targetHealth.IsLocal)
                {
                    ClientHitPacket hitPacket = new()
                    {
                        type = "hit",
                        id = NetworkManager.Instance.LocalPlayerId, 
                        targetId = targetHealth.PlayerId
                    };
                    NetworkManager.Instance.SendPacket(hitPacket);
                }
            }

            ReturnToPool();
        }

        private void ReturnToPool()
        {
            gameObject.SetActive(false);
            _pool.ReturnBullet(this);
        }
    }
}