using System;
using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Text;
using UnityEngine;

namespace Network
{
    public class NetworkManager : MonoBehaviour
    {
        public static NetworkManager Instance { get; private set; }

        [SerializeField] private string serverIp = "127.0.0.1";
        [SerializeField] private int serverPort = 7777;

        private UdpClient _udpClient;
        private IPEndPoint _serverEndPoint;
        private string _localPlayerId;
        private bool _isDisposed;

        private readonly ConcurrentQueue<string> _packetQueue = new();

        public event Action<ServerStatePacket> OnStateReceived;

        public string LocalPlayerId => _localPlayerId;

        private void Awake()
        {
            if (Instance == null) 
                Instance = this;
            else 
                Destroy(gameObject);

            _localPlayerId = "Player_" + UnityEngine.Random.Range(100, 1001);
            _udpClient = new UdpClient();
            _serverEndPoint = new IPEndPoint(IPAddress.Parse(serverIp), serverPort);
        }

        private void Start()
        {
            _udpClient.BeginReceive(ReceiveCallback, null);
        }

        private void Update()
        {
            while (_packetQueue.TryDequeue(out string rawJson))
            {
                try
                {
                    ServerStatePacket state = JsonUtility.FromJson<ServerStatePacket>(rawJson);
                    OnStateReceived?.Invoke(state);
                }
                catch (Exception e)
                {
                    Debug.LogError($"JSON parsing error: {e.Message}");
                }
            }
        }

        private void ReceiveCallback(IAsyncResult ar)
        {
            if (_isDisposed) return;

            try
            {
                IPEndPoint remoteEP = new IPEndPoint(IPAddress.Any, 0);
                byte[] bytes = _udpClient.EndReceive(ar, ref remoteEP);
                string message = Encoding.UTF8.GetString(bytes);

                _packetQueue.Enqueue(message);

                _udpClient.BeginReceive(ReceiveCallback, null);
            }
            catch (Exception e)
            {
                Debug.LogError($"UDP Receive error: {e.Message}");
            }
        }

        public void SendPacket<T>(T packet)
        {
            try
            {
                string json = JsonUtility.ToJson(packet);
                byte[] bytes = Encoding.UTF8.GetBytes(json);
                _udpClient.Send(bytes, bytes.Length, _serverEndPoint);
            }
            catch (Exception e)
            {
                Debug.LogError($"UDP Send error: {e.Message}");
            }
        }

        public void JoinGame(float startX, float startY, float startZ, float startRotY)
        {
            ClientJoinPacket joinPacket = new()
            {
                type = "join",
                id = _localPlayerId,
                x = startX,
                y = startY,
                z = startZ,
                rotY = startRotY
            };
            SendPacket(joinPacket);
        }

        private void OnDestroy()
        {
            _isDisposed = true;
            _udpClient?.Close();
        }
    }
}