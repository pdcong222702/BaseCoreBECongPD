using BaseApplication.Interface;
using CsvHelper;
using System.Globalization;
using System.IO;

namespace BaseInfrastructure.Files
{
    public class CsvBuilder : ICsvBuilder
    {
        public List<T> GetRecords<T>(string filePath) where T : class
        {
            using var streamReader = new StreamReader(filePath);
            using var csvReader = new CsvReader(streamReader, CultureInfo.InvariantCulture);
            return csvReader.GetRecords<T>().ToList();
        }

        public List<T> GetRecords<T>(StreamReader reader) where T : class
        {
            using var csvReader = new CsvReader(reader, CultureInfo.InvariantCulture);
            return csvReader.GetRecords<T>().ToList();
        }

        public void WriteRecords<T>(string filePath, List<T> records) where T : class
        {
            using var streamWriter = new StreamWriter(filePath);
            using var csvWriter = new CsvWriter(streamWriter, CultureInfo.InvariantCulture);
            csvWriter.WriteRecords(records);
        }

        public void WriteRecords<T>(StreamWriter writer, List<T> records) where T : class
        {
            using var csvWriter = new CsvWriter(writer, CultureInfo.InvariantCulture);
            csvWriter.WriteRecords(records);
        }
    }
}
