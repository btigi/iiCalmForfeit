namespace ii.CalmForfeit
{
    public class TblFile<T> where T : new()
    {
        public List<TblLine<T>> Lines { get; set; } = new();
        
        public List<T> GetRecords() => Lines.Where(l => l.Record != null).Select(l => l.Record!).ToList();
    }
}