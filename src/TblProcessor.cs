using System.Reflection;

namespace ii.CalmForfeit
{
    public class TblProcessor
    {
        public TblFile<T> Read<T>(string tblFilePath, TblType type) where T : new()
        {
            var lines = File.ReadAllLines(tblFilePath);
            var tblFile = new TblFile<T>();

            foreach (var line in lines)
            {
                var tblLine = new TblLine<T> { RawLine = line };

                // Check for blank lines
                if (string.IsNullOrWhiteSpace(line))
                {
                    tblLine.LineType = TblLineType.Blank;
                    tblFile.Lines.Add(tblLine);
                    continue;
                }

                // Check for comment lines (starting with ; or #)
                var trimmedLine = line.TrimStart();
                if (trimmedLine.StartsWith(";") || trimmedLine.StartsWith("#") || trimmedLine.StartsWith("//"))
                {
                    tblLine.LineType = TblLineType.Comment;
                    tblFile.Lines.Add(tblLine);
                    continue;
                }

                // Data line - check for end-of-line comment
                tblLine.LineType = TblLineType.Data;
                var dataLine = line;
                
                // Look for end-of-line comment (after ; or #)
                var commentIndex = -1;
                var semicolonIndex = line.IndexOf(';');
                var hashIndex = line.IndexOf('#');
                
                if (semicolonIndex >= 0 && hashIndex >= 0)
                    commentIndex = Math.Min(semicolonIndex, hashIndex);
                else if (semicolonIndex >= 0)
                    commentIndex = semicolonIndex;
                else if (hashIndex >= 0)
                    commentIndex = hashIndex;

                if (commentIndex >= 0)
                {
                    tblLine.EndOfLineComment = line.Substring(commentIndex);
                    dataLine = line.Substring(0, commentIndex);
                }

                // Split by comma and parse
                var fields = dataLine.Split(',');
                
                // Map fields to object properties
                var record = new T();
                var properties = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
                
                for (int i = 0; i < Math.Min(fields.Length, properties.Length); i++)
                {
                    var property = properties[i];
                    if (property.CanWrite)
                    {
                        // Trim whitespace around values
                        var value = fields[i].Trim();
                        
                        // Handle different property types
                        if (property.PropertyType == typeof(string))
                        {
                            property.SetValue(record, value);
                        }
                        else if (property.PropertyType == typeof(int) || property.PropertyType == typeof(int?))
                        {
                            if (int.TryParse(value, out int intValue))
                                property.SetValue(record, intValue);
                        }
                        else if (property.PropertyType == typeof(double) || property.PropertyType == typeof(double?))
                        {
                            if (double.TryParse(value, out double doubleValue))
                                property.SetValue(record, doubleValue);
                        }
                        else if (property.PropertyType == typeof(bool) || property.PropertyType == typeof(bool?))
                        {
                            if (bool.TryParse(value, out bool boolValue))
                                property.SetValue(record, boolValue);
                        }
                        else if (property.PropertyType == typeof(float) || property.PropertyType == typeof(float?))
                        {
                            if (float.TryParse(value, out float floatValue))
                                property.SetValue(record, floatValue);
                        }
                        else if (property.PropertyType == typeof(long) || property.PropertyType == typeof(long?))
                        {
                            if (long.TryParse(value, out long longValue))
                                property.SetValue(record, longValue);
                        }
                    }
                }
                
                tblLine.Record = record;
                tblFile.Lines.Add(tblLine);
            }

            return tblFile;
        }

        public void Write<T>(string tblFilePath, TblFile<T> tblFile) where T : new()
        {
            var lines = new List<string>();

            foreach (var tblLine in tblFile.Lines)
            {
                switch (tblLine.LineType)
                {
                    case TblLineType.Blank:
                        lines.Add(tblLine.RawLine);
                        break;
                    
                    case TblLineType.Comment:
                        lines.Add(tblLine.RawLine);
                        break;
                    
                    case TblLineType.Data:
                        if (tblLine.Record != null)
                        {
                            var properties = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
                            var values = new List<string>();
                            
                            foreach (var property in properties)
                            {
                                var value = property.GetValue(tblLine.Record);
                                values.Add(value?.ToString() ?? string.Empty);
                            }
                            
                            var dataLine = string.Join(",", values);
                            
                            if (!string.IsNullOrEmpty(tblLine.EndOfLineComment))
                                dataLine += " " + tblLine.EndOfLineComment;
                            
                            lines.Add(dataLine);
                        }
                        else
                        {
                            lines.Add(tblLine.RawLine);
                        }
                        break;
                }
            }

            File.WriteAllLines(tblFilePath, lines);
        }
    }
}