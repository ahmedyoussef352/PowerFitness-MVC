using System.Reflection;
using System.Text.Json;

namespace ProjectGym.DataAccess.Data.Seeder
{
    public class SeederJsonLoader
    {
        private static readonly JsonSerializerOptions jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true,
        };
        public static async Task<List<T>> LoadAsync<T>(string fileName)
        {
            var assembly = Assembly.GetExecutingAssembly();

            var path = Path.Combine(AppContext.BaseDirectory, "Data", "Seeder", fileName);

            if (!File.Exists(path))
            {
                throw new Exception("File is not found");
            }

            await using var fileStream = File.OpenRead(path);

            return await JsonSerializer.DeserializeAsync<List<T>>(fileStream, jsonOptions);
        }
    }
}
