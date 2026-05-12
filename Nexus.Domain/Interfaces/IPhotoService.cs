using Microsoft.AspNetCore.Http;

namespace Nexus.Domain.Interfaces;

public interface IPhotoService
{
    // بترفع الصورة وترجع مسارها الجديد
    Task<string> SaveToDiskAsync(IFormFile file);
    // بتمسح الصورة لو الأدمن مسح المنتج
    void DeleteFromDisk(string pictureUrl);
}