using DiaryApp.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using System.Threading.Tasks;

namespace DiaryApp.Servicies
{
    internal class FilesService : IFilesService
    {
        ISettingsService _service;
        public FilesService(ISettingsService settingsService) => _service = settingsService;

        public async Task<(Exception?, ICollection<FileData>)> LoadFilesAsync()
        {
            var settings = await _service.LoadSettingsAsync();
            if (!Directory.Exists(settings.Folder))
            {
                return (new DirectoryNotFoundException($"The directory {settings.Folder} doesn't exist!"), []);
            }
            var files = Directory.GetFiles(settings.Folder, "*.day");
            var fileData = new List<FileData>();
            foreach (var file in files)
            {
                var json = await File.ReadAllTextAsync(file);
                try
                {
                    fileData.Add(JsonSerializer.Deserialize<FileData>(json) ?? new FileData());
                }
                catch (Exception ex)
                {
                    return (ex, []);
                }
            }
            return (null, fileData);
        }

        public async Task<(bool, Exception?)> SaveFilesAsync(ICollection<FileData> fileInfos)
        {
            var settings = await _service.LoadSettingsAsync();
            
            if (!Directory.Exists(settings.Folder))
            {
                return (false, new DirectoryNotFoundException("The specified folder does not exist."));            
            }
            try
            {
                foreach (var fileName in Directory.GetFiles(settings.Folder, "*.day"))
                {
                    var f = new FileInfo(Path.Combine(settings.Folder, fileName));
                    f.Delete();
                }

                foreach (var file in fileInfos)
                {
                    var filePath = Path.Combine(settings.Folder, file.FileName.TrimStart('\\'));
                    var json = JsonSerializer.Serialize(file);
                    await File.WriteAllTextAsync($"{filePath}.day", json);
                }
            }
            catch (Exception ex)
            {
                return (false, ex);
            }

            return (true, null);
        }
    }
}
