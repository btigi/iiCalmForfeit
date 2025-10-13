namespace ii.CalmForfeit.Model
{
    public class RdfFileEntry
    {
        public string FileName { get; set; } = string.Empty;
        public Int16 Unknown { get; set; }
        public int FileLength { get; set; }
        public int FileOffset { get; set; }
    }
}