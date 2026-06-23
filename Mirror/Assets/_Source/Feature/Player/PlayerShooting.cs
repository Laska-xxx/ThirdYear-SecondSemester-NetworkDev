using Feature.Bullets;
using Core;
using Mirror;
using UnityEngine;

namespace Feature.Player
{
    public class PlayerShooting : NetworkBehaviour
    {
        [SerializeField] private int damage = 4;
        [SerializeField] private Transform shootPos;

        private InputListener _input;
        private BulletPool _pool;

        public void InitInput(InputListener input)
        {
            _input = input;
            _input.OnShootPressed += HandleShoot;
        }

        public void InitPool(BulletPool pool)
        {
            _pool = pool;
        }

        private void OnDestroy()
        {
            if (_input != null)
            {
                _input.OnShootPressed -= HandleShoot;
            }
        }

        private void HandleShoot()
        {
            if (!isLocalPlayer)
                return;

            CmdFire(shootPos.forward);
        }

        [Command]
        private void CmdFire(Vector3 direction) 
        {
            Shoot(direction);
        }

        [Server]
        public void Shoot(Vector3 direction)
        {
            if (_pool == null)
                return;

            Bullet bullet = _pool.GetBullet(shootPos.position, Quaternion.LookRotation(direction));

            if (bullet != null)
            {
                bullet.Init(direction, damage);
            }
        }
    }
}