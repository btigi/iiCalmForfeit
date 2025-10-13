namespace ii.CalmForfeit
{
    public class TblLine<T>
    {
        public TblLineType LineType { get; set; }
        public string RawLine { get; set; } = string.Empty;
        public T? Record { get; set; }
        public string? EndOfLineComment { get; set; }
    }
}