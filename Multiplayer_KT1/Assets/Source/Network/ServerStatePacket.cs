using System;

namespace Network
{
    [Serializable]
    public struct ServerStatePacket
    {
        public PlayerNetData[] players;
    }
}