using System;

namespace Network
{
    [Serializable]
    public struct ClientActionPacket
    {
        public string type;
        public string id;
    }
}