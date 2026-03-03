using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainArch.Application.Services.Contract.PictureService
{
    public interface IPictureHandleService
    {
        Task<string?> SaveFileAsync(IFormFile? file, string folderName, CancellationToken ct = default);
        Task DeleteFileAsync(string? fileUrl, CancellationToken ct = default);
    }
}
