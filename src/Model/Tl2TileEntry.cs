using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace ii.CalmForfeit.Model
{
    public class Tl2TileEntry
    {
        public int Index { get; set; }
        public byte Attribute { get; set; }
        public Image<Rgba32> Image { get; set; } = null!;
    }
}