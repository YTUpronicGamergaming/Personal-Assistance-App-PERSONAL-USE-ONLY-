using System.Text.Json;
using Personal_Assistance_App.Services.Logging;

namespace Personal_Assistance_App.Services.Local
{
    public class LocalStorageService : ILocalStorageService
    {
        private readonly string _baseDir;
        private readonly ILogService _logger;

        public LocalStorageService(ILogService logger)
        {
            _logger = logger;
            _baseDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "PersonalAssistanceApp");
            if (!Directory.Exists(_baseDir)) Directory.CreateDirectory(_baseDir);
        }

        private string PathFor(string filename) => Path.Combine(_baseDir, filename);

        public async Task SaveAsync<T>(string filename, T obj)
        {
            try
            {
                var path = PathFor(filename);
                var json = JsonSerializer.Serialize(obj, new JsonSerializerOptions { WriteIndented = true, PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
                await File.WriteAllTextAsync(path, json);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to save local file {filename}: {ex.Message}", ex, "LocalStorageService");
            }
        }

        public async Task<T?> LoadAsync<T>(string filename) where T : class
        {
            try
            {
                var path = PathFor(filename);
                if (!File.Exists(path)) return null;
                var json = await File.ReadAllTextAsync(path);
                return JsonSerializer.Deserialize<T>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to load local file {filename}: {ex.Message}", ex, "LocalStorageService");
                return null;
            }
        }

        public Task<bool> ExistsAsync(string filename)
        {
            return Task.FromResult(File.Exists(PathFor(filename)));
        }

        public Task DeleteAsync(string filename)
        {
            try
            {
                var path = PathFor(filename);
                if (File.Exists(path)) File.Delete(path);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to delete local file {filename}: {ex.Message}", ex, "LocalStorageService");
            }
            return Task.CompletedTask;
        }
    }
}