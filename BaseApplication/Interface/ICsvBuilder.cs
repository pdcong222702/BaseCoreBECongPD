namespace BaseApplication.Interface
{
    public interface ICsvBuilder
    {
        public List<T> GetRecords<T>(string filePath) where T : class;
        public List<T> GetRecords<T>(StreamReader reader) where T : class;
        public void WriteRecords<T>(string filePath, List<T> records) where T : class;
        public void WriteRecords<T>(StreamWriter writer, List<T> records) where T : class;
    }
}
