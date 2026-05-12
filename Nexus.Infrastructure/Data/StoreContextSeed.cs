using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nexus.Infrastructure.Data;
using System.Text.Json;
using global::Nexus.Domain.Entities;
using Nexus.Domain.Entities;


public class StoreContextSeed
{
    public static async Task SeedAsync(StoreContext context)
    {
        // 1. نتأكد إن جدول البراندات فاضي
        if (!context.Brands.Any())
        {
            var brandsData = File.ReadAllText("../Nexus.Infrastructure/Data/SeedData/brands.json");
            var brands = JsonSerializer.Deserialize<List<Brand>>(brandsData);
            if (brands != null)
            {
                context.Brands.AddRange(brands);
            }
        }

        // 2. نتأكد إن جدول الفئات فاضي
        if (!context.Categories.Any())
        {
            var categoriesData = File.ReadAllText("../Nexus.Infrastructure/Data/SeedData/categories.json");
            var categories = JsonSerializer.Deserialize<List<Category>>(categoriesData);
            if (categories != null)
            {
                context.Categories.AddRange(categories);
            }
        }

        // 3. نتأكد إن جدول المنتجات فاضي
        if (!context.Products.Any())
        {
            var productsData = File.ReadAllText("../Nexus.Infrastructure/Data/SeedData/products.json");
            var products = JsonSerializer.Deserialize<List<Product>>(productsData);
            if (products != null)
            {
                context.Products.AddRange(products);
            }
        }

        // حفظ التغييرات في الداتابيز
        if (context.ChangeTracker.HasChanges())
            await context.SaveChangesAsync();
    }
}
