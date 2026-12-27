using GymMangmentSystem.Services.Interface;

namespace GymMangmentSystem.Services.Classes
{
    public class AttatchmentService : IAttatchmentService
    {
        private const long maxFileSize = 5 * 1024 * 1024; 
        private static readonly string[] allowedExtensions = { ".jpg", ".jpeg", ".png" };
        private readonly IWebHostEnvironment _env;

        public AttatchmentService(IWebHostEnvironment env)
        {
            this._env = env;
        }

        public bool Delete(string fileName, string folderName)
        {
            if (string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(folderName)) return false;

            try
            {
                var fullPath = Path.Combine(GetFolderPath(folderName), Path.GetFileName(fileName));
                if (!File.Exists(fullPath)) return false;

                File.Delete(fullPath);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }

        public (Stream Stream, string ContentType)? GetFile(string fileName, string folderName)
        {
            if (string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(folderName)) return null;

            var fullPath = Path.Combine(GetFolderPath(folderName), Path.GetFileName(fileName));

            if (!File.Exists(fullPath)) return null;

            
            var contentType = Path.GetExtension(fullPath).ToLowerInvariant() switch

            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                _ => "application/octet-stream"

            };
            var stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read);

            return (stream, contentType);
        }


        public async Task<string?> UploadAsync(
            Stream fileStream,
            string fileName,
            string folderName,
            CancellationToken ct)
        {
            if (fileStream is null || !fileStream.CanRead)
                return null;

            if (fileStream.Length == 0 || fileStream.Length > maxFileSize)
                return null;

            var extension = Path.GetExtension(fileName).ToLowerInvariant();

            if (string.IsNullOrEmpty(extension) ||
                !allowedExtensions.Contains(extension))
                return null;

            var uploadsFolderPath = GetFolderPath(folderName);
            Directory.CreateDirectory(uploadsFolderPath);

            var storedFileName = $"{Guid.NewGuid()}{extension}";
            var fileFullPath = Path.Combine(uploadsFolderPath, storedFileName);

            try
            {
                await using var fs = new FileStream(
                    fileFullPath,
                    FileMode.CreateNew,
                    FileAccess.Write,
                    FileShare.None);

                await fileStream.CopyToAsync(fs, ct);

                return storedFileName;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Upload Error: {ex.Message}");
                return null;
            }
        }
        private string GetFolderPath(string folderName)
        {
 
            return Path.Combine(_env.ContentRootPath, folderName);
        }
    }
}
