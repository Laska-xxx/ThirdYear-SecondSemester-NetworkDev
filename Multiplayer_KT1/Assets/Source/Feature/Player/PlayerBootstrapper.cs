using Core;
using Feature.Bullets;
using Feature.UI;
using UnityEngine;

namespace Feature.Player
{
    public class PlayerBootstrapper : MonoBehaviour
    {
        [SerializeField] private PlayerMovement playerMovement;
        [SerializeField] private PlayerViewHandler playerViewHandler;
        [SerializeField] private PlayerShooting playerShooting;
        [SerializeField] private PlayerHealth playerHealth;
        [SerializeField] private PlayerHealthView playerHealthView;
        [SerializeField] private PlayerLifeController playerLifeController; 

        private string _playerId;
        private bool _isLocal;
        private InputListener _input;

        public void Bootstrap(string id, bool isLocal)
        {
            _playerId = id;
            _isLocal = isLocal;

            if (_isLocal)
            {
                _input = new InputListener();
                _input.Enable();
            }

            playerHealth.Init(id, isLocal);
            playerLifeController.Init(playerHealth);
            playerHealthView.Init(playerHealth);

            playerMovement.Init(_playerId, _isLocal, _input);
            playerViewHandler.Init(isLocal, _input);
            playerShooting.Init(isLocal, _input);

            if (!isLocal)
            {
                Destroy(GetComponentInChildren<Camera>().gameObject);
            }
        }

        private void OnDestroy()
        {
            if (_isLocal && _input != null)
            {
                _input.Dispose();
            }
        }
    }
}