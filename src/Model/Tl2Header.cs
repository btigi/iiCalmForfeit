namespace ii.CalmForfeit.Model
{
    public class Tl2Header
    {
        public byte[] Signature { get; set; } = Array.Empty<byte>(); // "TL2\0"
        public ushort Reserved { get; set; }
        public ushort TileCount { get; set; }
        public byte[] AdditionalData { get; set; } = Array.Empty<byte>();
    }
}