using Nexus.Domain.Entities;

namespace Nexus.Domain.Specifications;

public class ProductsWithTypesAndBrandsSpecification : BaseSpecification<Product>
{
    public ProductsWithTypesAndBrandsSpecification(ProductSpecParams productParams)
        : base(x =>
            (string.IsNullOrEmpty(productParams.Search) || x.Name.ToLower().Contains(productParams.Search)) &&
            (!productParams.BrandId.HasValue || x.BrandId == productParams.BrandId) &&
            (!productParams.CategoryId.HasValue || x.CategoryId == productParams.CategoryId)
        )
    {
        AddInclude(x => x.Brand);
        AddInclude(x => x.Category);

        // التعديل هنا: شيلنا الـ AddOrderBy اللي كانت فوق وحطيناها جوه الـ switch
        if (!string.IsNullOrEmpty(productParams.Sort))
        {
            switch (productParams.Sort)
            {
                case "priceAsc":
                    AddOrderBy(p => p.Price);
                    break;
                case "priceDesc":
                    AddOrderByDescending(p => p.Price);
                    break;
                default:
                    AddOrderBy(n => n.Name);
                    break;
            }
        }
        else
        {
            // لو اليوزر مبعتش أي ترتيب، رتب بالاسم افتراضياً
            AddOrderBy(n => n.Name);
        }

        ApplyPaging(productParams.PageSize * (productParams.PageIndex - 1), productParams.PageSize);
    }

    public ProductsWithTypesAndBrandsSpecification(int id) : base(x => x.Id == id)
    {
        AddInclude(x => x.Brand);
        AddInclude(x => x.Category);
    }
}