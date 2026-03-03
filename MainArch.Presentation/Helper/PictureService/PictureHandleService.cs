using MainArch.Application.Services.Contract.PictureService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainArch.Presentation.Helper.PictureService
{
    public class PictureHandleService : IPictureHandleService
    {
        private readonly IWebHostEnvironment _env;

        public PictureHandleService(IWebHostEnvironment env)
        {
            _env = env;
        }

        public async Task<string?> SaveFileAsync(IFormFile? file, string folderName, CancellationToken ct = default)
        {
            if (file is null || file.Length == 0) return null;

            var uploadsFolder = Path.Combine(_env.WebRootPath ?? "wwwroot", "Uploads", folderName);
            Directory.CreateDirectory(uploadsFolder);

            var safeFileName = Path.GetFileName(file.FileName);
            var uniqueFileName = $"{Guid.NewGuid():N}_{safeFileName}";
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            await using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream, ct);

            return $"/Uploads/{folderName}/{uniqueFileName}";
        }

        public Task DeleteFileAsync(string? fileUrl, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(fileUrl)) return Task.CompletedTask;

            var relativePath = fileUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
            var fullPath = Path.Combine(_env.WebRootPath ?? "wwwroot", relativePath);

            if (File.Exists(fullPath))
                File.Delete(fullPath);

            return Task.CompletedTask;
        }
    }
}
