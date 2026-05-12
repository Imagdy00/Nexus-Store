using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Nexus.API.Dtos;
using Nexus.API.Errors;
using Nexus.Domain.Entities;
using Nexus.Domain.Entities.OrderAggregate;
using Nexus.Domain.Interfaces;
using Nexus.Domain.Specifications;
namespace Nexus.API.Controllers;
[Authorize(Roles = "Admin")]
public class AdminController : BaseApiController
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPhotoService _photoService;
    private readonly ILogger<AdminController> _logger;
    private readonly IResponseCacheService _cacheService;
    private readonly IMapper _mapper;
    public AdminController(IUnitOfWork unitOfWork,
                       IPhotoService photoService,
                       ILogger<AdminController> logger,
                       IResponseCacheService cacheService,
                       IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _photoService = photoService;
        _logger = logger;
        _cacheService = cacheService;
        _mapper = mapper;
    }

    // ==========================================
    // 1. إدارة المنتجات (Product Management)
    // ==========================================

    [HttpPost("products")]
    public async Task<ActionResult<ProductToReturnDto>> CreateProduct([FromForm] ProductCreateDto productDto)
    {
        try
        {
            // 1. التأكيد اليدوي على وجود الصورة (لأننا شيلنا הـ [Required] من הـ DTO عشان הـ Edit يشتغل)
            if (productDto.Picture == null || productDto.Picture.Length == 0)
                return BadRequest(new ApiResponse(400, "Please upload a valid picture for the new product."));

            var brand = await _unitOfWork.Repository<Brand>().GetByIdAsync(productDto.BrandId);
            var category = await _unitOfWork.Repository<Category>().GetByIdAsync(productDto.CategoryId);

            if (brand == null || category == null)
                return BadRequest(new ApiResponse(400, "Invalid Brand or Category ID."));

            var pictureUrl = await _photoService.SaveToDiskAsync(productDto.Picture);
            _logger.LogInformation($"Picture saved at: {pictureUrl}");

            var product = new Product
            {
                Name = productDto.Name,
                Description = productDto.Description,
                Price = productDto.Price,
                PictureUrl = pictureUrl,
                BrandId = productDto.BrandId,
                CategoryId = productDto.CategoryId,
                Brand = brand,
                Category = category
            };

            _unitOfWork.Repository<Product>().Add(product);
            var result = await _unitOfWork.Complete();

            if (result <= 0)
            {
                _logger.LogError("UnitOfWork.Complete() returned 0.");
                return BadRequest(new ApiResponse(400, "Problem saving the product to the database."));
            }

            await _cacheService.RemoveCacheByPatternAsync("/api/products");

            return Ok(_mapper.Map<Product, ProductToReturnDto>(product));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Exception caught during CreateProduct.");
            return StatusCode(500, new ApiResponse(500, "Internal Server Error during product creation."));
        }
    }

    [HttpPut("products/{id}")]
    public async Task<ActionResult<ProductToReturnDto>> UpdateProduct(int id, [FromForm] ProductCreateDto productDto)
    {
        var product = await _unitOfWork.Repository<Product>().GetByIdAsync(id);
        if (product == null) return NotFound(new ApiResponse(404, "Product not found"));

        var brand = await _unitOfWork.Repository<Brand>().GetByIdAsync(productDto.BrandId);
        var category = await _unitOfWork.Repository<Category>().GetByIdAsync(productDto.CategoryId);

        if (brand == null || category == null)
            return BadRequest(new ApiResponse(400, "Invalid Brand or Category"));

        // تحديث البيانات الأساسية (أو الإبقاء على القديم لو مفيش جديد)
        product.Name = productDto.Name;
        product.Description = productDto.Description;
        product.Price = productDto.Price;
        product.BrandId = productDto.BrandId;
        product.CategoryId = productDto.CategoryId;
        product.Brand = brand;
        product.Category = category;

        // لو الأدمن رفع صورة جديدة، نمسح القديمة ونسيف الجديدة
        // (لو ما رفعش حاجة، الكود هيتجاهل ده وهيفضل محتفظ بالصورة القديمة)
        if (productDto.Picture != null && productDto.Picture.Length > 0)
        {
            _photoService.DeleteFromDisk(product.PictureUrl);
            product.PictureUrl = await _photoService.SaveToDiskAsync(productDto.Picture);
        }

        _unitOfWork.Repository<Product>().Update(product);
        var result = await _unitOfWork.Complete();

        // لو معملش أي تغيير وداس Save، הـ EF هيرجع 0.. فمش لازم נطلع إيرور هنا عشان הـ UX
        // if (result <= 0) return BadRequest(new ApiResponse(400, "Problem updating product"));

        await _cacheService.RemoveCacheByPatternAsync("/api/products");

        return Ok(_mapper.Map<Product, ProductToReturnDto>(product));
    }

    [HttpDelete("products/{id}")]
    public async Task<ActionResult> DeleteProduct(int id)
    {
        var product = await _unitOfWork.Repository<Product>().GetByIdAsync(id);
        if (product == null) return NotFound(new ApiResponse(404));

        _photoService.DeleteFromDisk(product.PictureUrl);
        _unitOfWork.Repository<Product>().Delete(product);

        var result = await _unitOfWork.Complete();
        if (result <= 0) return BadRequest(new ApiResponse(400, "Problem deleting product"));

        await _cacheService.RemoveCacheByPatternAsync("/api/products");

        return Ok();
    }

    // ==========================================
    // 2. إدارة الطلبات (Order Management)
    // ==========================================

    [HttpGet("orders")]
    public async Task<ActionResult<IReadOnlyList<OrderToReturnDto>>> GetAllOrders()
    {
        var spec = new OrdersWithItemsAndOrderingSpecification();
        var orders = await _unitOfWork.Repository<Order>().ListAsync(spec);

        return Ok(_mapper.Map<IReadOnlyList<OrderToReturnDto>>(orders));
    }

    [HttpPut("orders/{id}/ship")]
    public async Task<ActionResult<OrderToReturnDto>> ShipOrder(int id)
    {
        var spec = new OrdersWithItemsAndOrderingSpecification(id, "");
        var order = await _unitOfWork.Repository<Order>().GetEntityWithSpec(spec);

        if (order == null) return NotFound(new ApiResponse(404, "Order not found"));

        if (order.Status == OrderStatus.Pending)
            return BadRequest(new ApiResponse(400, "Cannot ship an unpaid order!"));

        order.Status = (OrderStatus)Enum.Parse(typeof(OrderStatus), "Shipped");

        _unitOfWork.Repository<Order>().Update(order);
        var result = await _unitOfWork.Complete();

        if (result <= 0) return BadRequest(new ApiResponse(400, "Problem updating order status"));

        return Ok(_mapper.Map<OrderToReturnDto>(order));
    }
}