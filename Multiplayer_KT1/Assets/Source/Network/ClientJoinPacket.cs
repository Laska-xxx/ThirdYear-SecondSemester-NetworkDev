using System;

namespace Network
{
    [Serializable]
    public struct ClientJoinPacket
    {
        public string type;
        public string id;
        public float x;
        public float y;
        public float z;
        public float rotY;
    }
}