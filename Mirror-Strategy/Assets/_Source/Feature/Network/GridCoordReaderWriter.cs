using Mirror;
using Feature.Grid;

namespace Feature.Network
{
    public static class GridCoordReaderWriter
    {
        public static void WriteGridCoord(this NetworkWriter writer, GridCoord value)
        {
            writer.WriteInt(value.x);
            writer.WriteInt(value.y);
        }

        public static GridCoord ReadGridCoord(this NetworkReader reader)
        {
            return new GridCoord(reader.ReadInt(), reader.ReadInt());
        }
    }
}
