using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nexus.Domain.Specifications;

public class ProductSpecParams
{
    private const int MaxPageSize = 50; // أقصى عدد منتجات مسموح به في المرة الواحدة
    public int PageIndex { get; set; } = 1; // الصفحة رقم كام

    private int _pageSize = 6; // الافتراضي 6 منتجات
    public int PageSize
    {
        get => _pageSize;
        set => _pageSize = (value > MaxPageSize) ? MaxPageSize : value;
    }

    public int? BrandId { get; set; }
    public int? CategoryId { get; set; }
    public string? Sort { get; set; }
    private string? _search;
    public string? Search
    {
        get => _search;
        set => _search = value?.ToLower();
    }
}