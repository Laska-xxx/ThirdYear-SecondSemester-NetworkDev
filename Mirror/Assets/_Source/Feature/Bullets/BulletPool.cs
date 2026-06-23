using Feature.UI;
using Mirror;
using System.Collections.Generic;
using UnityEngine;

namespace Feature.Bullets
{
    public class BulletPool : NetworkBehaviour
    {
        public static BulletPool Instance { get; private set; }

        [SerializeField] private GameObject bulletPrefab;
        [SerializeField] private int poolSize = 20;

        private Queue<Bullet> _pool = new Queue<Bullet>();

        private void Awake()
        {
            Instance = this;
        }

        public override void OnStartServer()
        {
            base.OnStartServer();

            for (int i = 0; i < poolSize; i++)
            {
                GameObject obj = Instantiate(bulletPrefab, Vector3.zero, Quaternion.identity, transform);
                Bullet bullet = obj.GetComponent<Bullet>();
                bullet.SetPool(this);
                obj.SetActive(false);
                _pool.Enqueue(bullet);
            }
        }

        public Bullet GetBullet(Vector3 position, Quaternion rotation)
        {
            if (!NetworkServer.active)
                return null;

            if (_pool.Count == 0) 
                return null;

            Bullet bullet = _pool.Dequeue();
            bullet.transform.SetPositionAndRotation(position, rotation);
            bullet.gameObject.SetActive(true);
            NetworkServer.Spawn(bullet.gameObject);
            return bullet;
        }

        public void ReturnBullet(Bullet bullet)
        {
            if (!NetworkServer.active) return;

            NetworkServer.UnSpawn(bullet.gameObject);
            bullet.gameObject.SetActive(false);
            _pool.Enqueue(bullet);
        }
    }
}