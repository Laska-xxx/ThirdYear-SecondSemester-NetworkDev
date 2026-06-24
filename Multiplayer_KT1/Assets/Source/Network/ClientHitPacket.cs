using System;

namespace Network
{
    [Serializable]
    public struct ClientHitPacket
    {
        public string type;
        public string id;
        public string targetId;
    }
}