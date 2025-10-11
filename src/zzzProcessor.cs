namespace ii.CalmForfeit
{
    public class zzzProcessor
    {
        public void Process(string filepath)
        {
            using var br = new BinaryReader(File.Open(filepath, FileMode.Open));
            _ = br.ReadInt32();
            var fileBlockSize = br.ReadInt32(); // 41984
            _ = br.ReadInt32(); // 0
            _ = br.ReadInt32(); // 9
            _ = br.ReadInt32(); // 2
            _ = br.ReadInt32(); // 64 // offset to file sizes?
            _ = br.ReadInt32(); // 1
            _ = br.ReadInt32(); // 0
            _ = br.ReadInt32(); // 0
            _ = br.ReadInt32(); // 0
            var fileCount = br.ReadInt32(); // 164 // number of files? the archive is 51mb, so each file would be ~300kb
            _ = br.ReadInt32(); // 64 // offset to file sizes?
            _ = br.ReadInt32(); // 0
            _ = br.ReadInt32(); // 0
            _ = br.ReadInt32(); // 0

            /*
            first 10 filesizes, nowhere near 300kb :-/
            16091
            5481
            26829
            36951
            17302
            6692
            28040
            38162
            18513
            7903
            */
            var fileSizes = new List<int>();
            for (var i = 0; i < fileCount; i++)
            {
                var fileSize = br.ReadInt32();
                Console.WriteLine(fileSize);
                _ = br.ReadBytes(252);
                fileSizes.Add(fileSize);
            }

            // we end up at offset 42044, which is the start of some data.

            // The combined length of all file sizes is way smaller than the file size
            //   are the files compressed
            //   are they offsets rather than file sizes (no, they are all below 50,000 whereas the file is 54381313 bytes)
            //   are all files a fixed size and the 'file size' indicates how much of the fixed size is used?
            // NB. There are no filenames in the archive, so everything is compressed, encryped, hard-coded or stored elsewhere
            // The SDC files reference SMK files, which are probably in this archive

            //var filename = $"out_{i}.bin";
            //var b = br.ReadBytes(fileSize);
            //File.WriteAllBytes(filename, b);
        }
    }
}