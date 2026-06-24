using System.Collections.Generic;
using UnityEngine;

namespace Feature.Bullets
{
    public class BulletPool : MonoBehaviour
    {
        public static BulletPool Instance { get; private set; }

        [SerializeField] private Bullet bulletPrefab;
        [SerializeField] private int poolSize = 20;

        private readonly Queue<Bullet> _pool = new();

        private void Awake()
        {
            if (Instance == null) 
                Instance = this;
            else 
                Destroy(gameObject);

            for (int i = 0; i < poolSize; i++)
            {
                Bullet bullet = Instantiate(bulletPrefab, transform);
                bullet.gameObject.SetActive(false);
                bullet.SetupPool(this);
                _pool.Enqueue(bullet);
            }
        }

        public Bullet GetBullet()
        {
            if (_pool.Count > 0)
            {
                return _pool.Dequeue();
            }

            Bullet bullet = Instantiate(bulletPrefab, transform);
            bullet.SetupPool(this);
            return bullet;
        }

        public void ReturnBullet(Bullet bullet)
        {
            _pool.Enqueue(bullet);
        }
    }
}