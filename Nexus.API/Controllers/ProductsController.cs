using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Nexus.API.Dtos;
using Nexus.API.Helpers;
using Nexus.Domain.Entities;
using Nexus.Domain.Interfaces;
using Nexus.Domain.Specifications;
namespace Nexus.API.Controllers;
public class ProductsController : BaseApiController
{
    private readonly IGenericRepository<Product> _productsRepo;
    private readonly IGenericRepository<Brand> _brandsRepo;
    private readonly IGenericRepository<Category> _categoriesRepo;
    private readonly IMapper _mapper;
    public ProductsController(
    IGenericRepository<Product> productsRepo,
    IGenericRepository<Brand> brandsRepo,
    IGenericRepository<Category> categoriesRepo,
    IMapper mapper)
    {
        _productsRepo = productsRepo;
        _brandsRepo = brandsRepo;
        _categoriesRepo = categoriesRepo;
        _mapper = mapper;
    }

    // 1. الحصول على كل المنتجات (مع كاش لمدة 10 دقائق)
    [Cached(600)]
    [HttpGet]
    public async Task<ActionResult<Pagination<ProductToReturnDto>>> GetProducts(
        [FromQuery] ProductSpecParams productParams)
    {
        var spec = new ProductsWithTypesAndBrandsSpecification(productParams);
        var countSpec = new ProductWithFiltersForCountSpecification(productParams);

        var totalItems = await _productsRepo.CountAsync(countSpec);
        var products = await _productsRepo.ListAsync(spec);

        var data = _mapper.Map<IReadOnlyList<ProductToReturnDto>>(products);

        return Ok(new Pagination<ProductToReturnDto>(
            productParams.PageIndex,
            productParams.PageSize,
            totalItems,
            data));
    }

    // 2. الحصول على منتج واحد (مع كاش لمدة 10 دقائق)
    [Cached(600)]
    [HttpGet("{id}")]
    public async Task<ActionResult<ProductToReturnDto>> GetProduct(int id)
    {
        var spec = new ProductsWithTypesAndBrandsSpecification(id);
        var product = await _productsRepo.GetEntityWithSpec(spec);

        if (product == null) return NotFound();

        return Ok(_mapper.Map<ProductToReturnDto>(product));
    }

    // 3. الحصول على البراندات (كاش لمدة ساعتين لأنها لا تتغير كثيراً)
    [Cached(7200)]
    [HttpGet("brands")]
    public async Task<ActionResult<IReadOnlyList<Brand>>> GetBrands()
    {
        return Ok(await _brandsRepo.ListAllAsync());
    }

    // 4. الحصول على الفئات (كاش لمدة ساعتين)
    [Cached(7200)]
    [HttpGet("categories")]
    public async Task<ActionResult<IReadOnlyList<Category>>> GetCategories()
    {
        return Ok(await _categoriesRepo.ListAllAsync());
    }
}