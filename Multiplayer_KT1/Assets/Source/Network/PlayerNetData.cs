using System;

namespace Network
{
    [Serializable]
    public struct PlayerNetData
    {
        public string id;
        public float x;
        public float y;
        public float z;
        public float rotY;
        public int hp;
        public bool isDead;
    }
}