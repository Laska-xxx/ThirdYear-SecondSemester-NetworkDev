using Core;
using Feature.Bullets;
using UnityEngine;

namespace Feature.Player
{
    public class PlayerShooting : MonoBehaviour
    {
        [SerializeField] private Transform shootPoint;

        private bool _isLocal;
        private InputListener _input;

        public void Init(bool isLocal, InputListener input)
        {
            _isLocal = isLocal;
            _input = input;

            if (_isLocal)
            {
                _input.OnShootPressed += Shoot;
            }
        }

        private void Shoot()
        {
            SpawnBulletVisual();
        }

        public void SpawnBulletVisual()
        {
            Bullet bullet = BulletPool.Instance.GetBullet();
            bullet.transform.SetPositionAndRotation(shootPoint.position, shootPoint.rotation);
            bullet.Launch(_isLocal);
        }

        private void OnDestroy()
        {
            if (_isLocal && _input != null)
            {
                _input.OnShootPressed -= Shoot;
            }
        }
    }
}