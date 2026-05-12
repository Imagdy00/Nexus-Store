using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace Nexus.API.Dtos;

public class ProductCreateDto
{
    [Required]
    public string Name { get; set; } = null!;

    [Required]
    public string Description { get; set; } = null!;

    [Required]
    [Range(0.1, 10000, ErrorMessage = "Price must be greater than zero")]
    public decimal Price { get; set; }

    // التعديل هنا: شلنا الـ [Required] وحطينا ?
    public IFormFile? Picture { get; set; }

    [Required]
    public int BrandId { get; set; }

    [Required]
    public int CategoryId { get; set; }
}