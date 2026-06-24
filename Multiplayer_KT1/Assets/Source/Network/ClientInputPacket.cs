using System;

namespace Network
{
    [Serializable]
    public struct ClientInputPacket
    {
        public string type;
        public string id;
        public float inputX;
        public float inputZ;
        public float rotY;
    }
}