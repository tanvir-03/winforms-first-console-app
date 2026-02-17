using System.Text.Json;

namespace WinFormsFirstApp.Services
{
    public sealed class JsonDataStore
    {
        private readonly JsonSerializerOptions _serializerOptions = new()
        {
            WriteIndented = true
        };

        public T Load<T>(string path) where T : class, new()
        {
            try
            {
                if (!File.Exists(path))
                {
                    return new T();
                }

                var json = File.ReadAllText(path);
                var data = JsonSerializer.Deserialize<T>(json, _serializerOptions);
                return data ?? new T();
            }
            catch
            {
                return new T();
            }
        }

        public void Save<T>(string path, T data)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            var json = JsonSerializer.Serialize(data, _serializerOptions);
            File.WriteAllText(path, json);
        }
    }
}

