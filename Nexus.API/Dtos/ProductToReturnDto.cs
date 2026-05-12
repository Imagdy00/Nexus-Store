namespace Nexus.API.Dtos;

public class ProductToReturnDto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Description { get; set; } = null!;
    public decimal Price { get; set; }
    public string PictureUrl { get; set; } = null!;

    // هنا بقى السحر: بدل ما نرجع الـ Object كامل، هنرجع اسمه بس
    public string BrandName { get; set; } = null!;
    public string CategoryName { get; set; } = null!;
}