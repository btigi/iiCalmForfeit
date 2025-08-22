using ii.CalmForfeit.Model;

namespace ii.CalmForfeit
{
    public class RdfProcessor
    {
        public List<(string filename, byte[] bytes)> Process(string filename)
        {
            var result = new List<(string filename, byte[] bytes)>();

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
                    FileLength = fileEntryLength,
                    FileOffset = fileEntryOffset
                });
            }

            foreach (var fileEntry in rdfEntries)
            {
                br.BaseStream.Seek(fileEntry.FileOffset, SeekOrigin.Begin);
                var fileBytes = br.ReadBytes(fileEntry.FileLength);
                result.Add((fileEntry.FileName, fileBytes));
            }

            return result;
        }
    }
}