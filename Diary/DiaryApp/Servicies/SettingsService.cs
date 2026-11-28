using DiaryApp.Models;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;

namespace DiaryApp.Servicies
{
    internal class SettingsService : ISettingsService
    {
        private readonly string _settingsFilePath = "settings.json";

        public SettingsService()
        {
        }

        public async Task<Settings> LoadSettingsAsync()
        {
            if (!File.Exists(_settingsFilePath))
            {
                return new Settings();
            }
            var json = await File.ReadAllTextAsync(_settingsFilePath);
            return JsonSerializer.Deserialize<Settings>(json) ?? new Settings();
        }
        public async Task SaveSettingsAsync(Settings settings)
        {
            JsonSerializerOptions options = new();
            string json = JsonSerializer.Serialize(settings, options);
            await File.WriteAllTextAsync(_settingsFilePath, json);
        }
    }
}
