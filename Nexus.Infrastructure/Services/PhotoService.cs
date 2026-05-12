using Microsoft.AspNetCore.Http;
using Nexus.Domain.Interfaces;

namespace Nexus.Infrastructure.Services;

public class PhotoService : IPhotoService
{
    public async Task<string> SaveToDiskAsync(IFormFile file)
    {
        // 1. توليد اسم عشوائي
        var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);

        // 2. تحديد المسار
        var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "products");

        // لو الفولدر مش موجود، كريته (دي اللي كانت ممكن توقف الدنيا)
        if (!Directory.Exists(uploadsFolder))
        {
            Directory.CreateDirectory(uploadsFolder);
        }

        var fullPath = Path.Combine(uploadsFolder, fileName);

        // 3. الحفظ الفعلي
        using (var fileStream = new FileStream(fullPath, FileMode.Create))
        {
            await file.CopyToAsync(fileStream);
        }

        // 4. إرجاع المسار للـ DB
        return "images/products/" + fileName;
    }

    public void DeleteFromDisk(string pictureUrl)
    {
        var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", pictureUrl.TrimStart('/'));
        if (File.Exists(path))
        {
            File.Delete(path);
        }
    }
}