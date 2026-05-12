using Nexus.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nexus.Domain.Entities;
public class Product : BaseEntity
{
    public string Name { get; set; } = null!; // null! يعني بقول للـ Compiler متقلقش هديها قيمة
    public string Description { get; set; } = null!;
    public decimal Price { get; set; }
    public string PictureUrl { get; set; } = null!;

    // ربط الجداول (Relationships)
    // المنتج يتبع فئة واحدة (Category)
    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!; // Navigation Property

    public int BrandId { get; set; }
    public Brand Brand { get; set; } = null!;
}
