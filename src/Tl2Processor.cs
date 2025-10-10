using ii.CalmForfeit.Model;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace ii.CalmForfeit
{
    public class Tl2Processor
    {
        private const byte Transparency = 0;
        private const int TileSize = 1092;

        public List<Tl2TileEntry> Read(string tl2FilePath, string tlhFilePath, string paletteFilePath = "colormap.dat")
        {
            var palette = ReadPalette(paletteFilePath);
            var result = new List<Tl2TileEntry>();

            using var br = new BinaryReader(File.Open(tl2FilePath, FileMode.Open));

            var header = new Tl2Header
            {
                Signature = br.ReadBytes(4), // TL2\0
                Reserved = br.ReadUInt16(),
                TileCount = br.ReadUInt16(),
                AdditionalData = br.ReadBytes(8)
            };

            if (header.Signature[0] != 'T' || header.Signature[1] != 'L' || header.Signature[2] != '2' || header.Signature[3] != '\0')
            {
                throw new InvalidDataException("Invalid TL2 file signature.");
            }

            // Read TLH attributes if file exists
            byte[] attributes = new byte[header.TileCount];
            if (File.Exists(tlhFilePath))
            {
                var tlhData = File.ReadAllBytes(tlhFilePath);
                if (tlhData.Length != header.TileCount)
                {
                    throw new InvalidDataException($"TLH file size ({tlhData.Length}) doesn't match tile count ({header.TileCount})");
                }
                attributes = tlhData;
            }

            // Read tiles
            for (var i = 0; i < header.TileCount; i++)
            {
                var tileData = br.ReadBytes(TileSize);
                var attribute = attributes[i];

                var image = DecodeTile(tileData, palette);

                var tileEntry = new Tl2TileEntry
                {
                    Index = i,
                    Attribute = attribute,
                    Image = image
                };

                result.Add(tileEntry);
            }

            return result;
        }

        private Image<Rgba32> DecodeTile(byte[] tileData, Colour[] palette)
        {
            // Parse tile data respecting 0x00 0x00 markers as row separators
            var rows = new List<List<byte>>();
            var currentRow = new List<byte>();

            for (var i = 0; i < tileData.Length - 1; i++)
            {
                if (tileData[i] == 0x00 && tileData[i + 1] == 0x00)
                {
                    if (currentRow.Count > 0)
                    {
                        rows.Add(new List<byte>(currentRow));
                        currentRow.Clear();
                    }
                    i++;
                }
                else
                {
                    currentRow.Add(tileData[i]);
                }
            }

            if (currentRow.Count > 0)
            {
                rows.Add(currentRow);
            }

            if (rows.Count == 0)
            {
                return new Image<Rgba32>(1, 1, new Rgba32(0, 0, 0, 0));
            }

            var maxWidth = rows.Max(r => r.Count);
            var height = rows.Count;

            var image = new Image<Rgba32>(maxWidth, height);

            for (var y = 0; y < rows.Count; y++)
            {
                var row = rows[y];
                // Center shorter rows for isometric shape
                var xOffset = (maxWidth - row.Count) / 2;

                for (var x = 0; x < row.Count; x++)
                {
                    byte paletteIndex = row[x];
                    var color = palette[paletteIndex];

                    if (paletteIndex == Transparency)
                    {
                        image[xOffset + x, y] = new Rgba32(0, 0, 0, 0);
                    }
                    else
                    {
                        image[xOffset + x, y] = new Rgba32(color.Red, color.Green, color.Blue, 255);
                    }
                }
            }

            return image;
        }

        private Colour[] ReadPalette(string filePath)
        {
            const int PaletteSize = 256;
            const int ColorSize = 4; // RGBA

            var palette = new Colour[PaletteSize];

            using var br = new BinaryReader(File.Open(filePath, FileMode.Open, FileAccess.Read));

            // Read first 256 colors (1024 bytes)
            for (var i = 0; i < PaletteSize; i++)
            {
                if (br.BaseStream.Position + ColorSize > br.BaseStream.Length)
                {
                    // Default to magenta if palette file is too short
                    palette[i] = new Colour(255, 0, 255, 255);
                    continue;
                }

                var r = br.ReadByte();
                var g = br.ReadByte();
                var b = br.ReadByte();
                var a = br.ReadByte();
                palette[i] = new Colour(r, g, b, a);
            }

            return palette;
        }

        private class Colour
        {
            public Colour(byte red, byte green, byte blue, byte alpha)
            {
                Red = red;
                Green = green;
                Blue = blue;
                Alpha = alpha;
            }

            public byte Red { get; set; }
            public byte Green { get; set; }
            public byte Blue { get; set; }
            public byte Alpha { get; set; }
        }
    }
}