using Nexus.Domain.Entities;
using Nexus.Domain.Entities.OrderAggregate;
using Nexus.Domain.Interfaces;
using Nexus.Domain.Specifications; // مهم جداً عشان يشوف الـ Spec الجديدة

namespace Nexus.Infrastructure.Services;

public class OrderService : IOrderService
{
    private readonly IBasketRepository _basketRepo;
    private readonly IUnitOfWork _unitOfWork;

    public OrderService(IBasketRepository basketRepo, IUnitOfWork unitOfWork)
    {
        _basketRepo = basketRepo;
        _unitOfWork = unitOfWork;
    }

    public async Task<Order?> CreateOrderAsync(string buyerEmail, int deliveryMethodId, string basketId, Nexus.Domain.Entities.OrderAggregate.Address shippingAddress)
    {
        // 1. الحصول على السلة من الـ Redis
        var basket = await _basketRepo.GetBasketAsync(basketId);

        // 2. الحصول على المنتجات من مستودع المنتجات لضمان الأسعار الحقيقية
        var items = new List<OrderItem>();
        foreach (var item in basket!.Items)
        {
            var productItem = await _unitOfWork.Repository<Product>().GetByIdAsync(item.Id);
            var itemOrdered = new ProductItemOrdered(productItem!.Id, productItem.Name, productItem.PictureUrl);
            var orderItem = new OrderItem(itemOrdered, productItem.Price, item.Quantity);
            items.Add(orderItem);
        }

        // 3. الحصول على طريقة الشحن
        var deliveryMethod = await _unitOfWork.Repository<DeliveryMethod>().GetByIdAsync(deliveryMethodId);

        // 4. حساب المجموع الفرعي (Subtotal)
        var subtotal = items.Sum(item => item.Price * item.Quantity);

        // 5. إنشاء الطلب
        var order = new Order(buyerEmail, shippingAddress, deliveryMethod!, items, subtotal);
        _unitOfWork.Repository<Order>().Add(order);

        // 6. حفظ التغييرات في قاعدة البيانات (Atomicity عبر Unit of Work)
        var result = await _unitOfWork.Complete();

        if (result <= 0) return null;

        // 7. مسح السلة بعد نجاح عملية الشراء
        await _basketRepo.DeleteBasketAsync(basketId);

        return order;
    }

    public async Task<IReadOnlyList<Order>> GetOrdersForUserAsync(string buyerEmail)
    {
        // استخدام الـ Specification لضمان عمل الـ Includes (Eager Loading)
        var spec = new OrdersWithItemsAndOrderingSpecification(buyerEmail);

        return await _unitOfWork.Repository<Order>().ListAsync(spec);
    }

    public async Task<Order?> GetOrderByIdAsync(int id, string buyerEmail)
    {
        // استخدام الـ Specification لجلب طلب واحد بكل تفاصيله
        var spec = new OrdersWithItemsAndOrderingSpecification(id, buyerEmail);

        return await _unitOfWork.Repository<Order>().GetEntityWithSpec(spec);
    }

    public async Task<IReadOnlyList<DeliveryMethod>> GetDeliveryMethodsAsync()
    {
        return await _unitOfWork.Repository<DeliveryMethod>().ListAllAsync();
    }
}