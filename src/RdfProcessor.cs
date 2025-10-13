using ii.CalmForfeit.Model;

namespace ii.CalmForfeit
{
    public class RdfProcessor
    {
        public List<(string filename, Int16 unknown, byte[] bytes)> Read(string filename)
        {
            var result = new List<(string filename, Int16 unknown, byte[] bytes)>();

            using var br = new BinaryReader(File.OpenRead(filename));

            br.ReadBytes(192); // header / copyright message
            _ = br.ReadInt16(); // 538
            _ = br.ReadInt16(); // 256
            _ = br.ReadInt16(); // 1
            var fileCount = br.ReadInt16();
            var fileOffset = br.ReadInt32();

            br.BaseStream.Seek(fileOffset, SeekOrigin.Begin);

            var rdfEntries = new List<RdfFileEntry>(fileCount);
            for (var i = 0; i < fileCount; i++)
            {
                var fileEntryName = br.ReadBytes(118);
                var unknown = br.ReadInt16();
                var fileEntryLength = br.ReadInt32();
                var fileEntryOffset = br.ReadInt32();
                rdfEntries.Add(new RdfFileEntry
                {
                    FileName = System.Text.Encoding.ASCII.GetString(fileEntryName).TrimEnd('\0'),
                    Unknown = unknown,
                    FileLength = fileEntryLength,
                    FileOffset = fileEntryOffset
                });
            }

            foreach (var fileEntry in rdfEntries)
            {
                br.BaseStream.Seek(fileEntry.FileOffset, SeekOrigin.Begin);
                var fileBytes = br.ReadBytes(fileEntry.FileLength);
                result.Add((fileEntry.FileName, fileEntry.Unknown, fileBytes));
            }

            return result;
        }

        public void Write(List<(string filename, Int16 unknown, byte[] bytes)> files, string outputFilename)
        {
            using var bw = new BinaryWriter(File.Create(outputFilename));

            var header = new byte[192];
            var position = 0;
            var part1 = System.Text.Encoding.ASCII.GetBytes("Resource Data File ");
            Array.Copy(part1, 0, header, position, part1.Length);
            position += part1.Length;
            header[position++] = 0xFE;
            var part2 = System.Text.Encoding.ASCII.GetBytes(" Copyright (c) 1997 Ion Storm, Ltd.");
            Array.Copy(part2, 0, header, position, part2.Length);
            position += part2.Length;
            header[position++] = 0x0A;
            position += 8;
            header[position++] = 0x0D;
            var part3 = System.Text.Encoding.ASCII.GetBytes("Dominion Wave Audio Files");
            Array.Copy(part3, 0, header, position, part3.Length);
            position += part3.Length;
            // Array entries default to null
            bw.Write(header);
            bw.Write((short)538);
            bw.Write((short)256);
            bw.Write((short)1);
            bw.Write((short)files.Count);
           
            var totalFileDataSize = files.Sum(f => f.bytes.Length);
            
            var headerSize = 204; // 192 + 2 + 2 + 2 + 2 + 4
            var fileEntryTableOffset = headerSize + totalFileDataSize;
            bw.Write(fileEntryTableOffset);

            var currentFileOffset = headerSize;
            var fileOffsets = new List<(string filename, int offset, int length, Int16 unknown)>();
            foreach (var (filename, unknown, bytes) in files)
            {
                fileOffsets.Add((filename, currentFileOffset, bytes.Length, unknown));
                bw.Write(bytes);
                currentFileOffset += bytes.Length;
            }

            foreach (var (filename, offset, length, unknown) in fileOffsets)
            {
                var filenameBytes = new byte[118];
                var encodedFilename = System.Text.Encoding.ASCII.GetBytes(filename);
                Array.Copy(encodedFilename, filenameBytes, Math.Min(encodedFilename.Length, 118));
                bw.Write(filenameBytes);
                bw.Write((short)unknown);
                bw.Write(length);
                bw.Write(offset);
            }
        }
    }
}