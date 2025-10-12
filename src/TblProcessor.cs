using CsvHelper;
using CsvHelper.Configuration;
using System.Globalization;

namespace ii.CalmForfeit
{
    public class TblProcessor
    {
        public List<T> Read<T>(string tblFilePath, TblType type)
        {
            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                HasHeaderRecord = false,
            };

            using var reader = new StreamReader(tblFilePath);
            using var csv = new CsvReader(reader, config);
            var records = csv.GetRecords<T>().ToList();
            return records;
        }
    }
}