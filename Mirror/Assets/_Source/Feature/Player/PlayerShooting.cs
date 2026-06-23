using Core;
using Feature.Bullets;
using Feature.Teams;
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
        private PlayerTeam _team;

        public void Init(InputListener input, PlayerTeam playerTeam)
        {
            _input = input;
            _team = playerTeam;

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

            CmdFire(shootPos.forward, _team.CurrentTeam);
        }

        [Command]
        private void CmdFire(Vector3 direction, Team team) 
        {
            Shoot(direction, team);
        }

        [Server]
        public void Shoot(Vector3 direction, Team team)
        {
            if (_pool == null)
                return;

            Bullet bullet = _pool.GetBullet(shootPos.position, Quaternion.LookRotation(direction));

            if (bullet != null)
            {
                bullet.Init(direction, damage, team);
            }
        }
    }
}