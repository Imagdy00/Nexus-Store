using Nexus.Domain.Entities.OrderAggregate;

namespace Nexus.Domain.Specifications;

public class OrdersWithItemsAndOrderingSpecification : BaseSpecification<Order>
{
    // Constructor 1: مخصص للـ Admin (بيجيب كل الأوردرات بتاعت كل الناس ويرتبهم)
    public OrdersWithItemsAndOrderingSpecification()
    {
        AddInclude(o => o.OrderItems);
        AddInclude(o => o.DeliveryMethod); // السطر ده اللي بيحل المشكلة
        AddOrderByDescending(o => o.OrderDate);
    }

    // Constructor 2: لجلب كل طلبات يوزر معين (بالإيميل)
    public OrdersWithItemsAndOrderingSpecification(string email)
        : base(o => o.BuyerEmail == email)
    {
        AddInclude(o => o.OrderItems);
        AddInclude(o => o.DeliveryMethod);
        AddOrderByDescending(o => o.OrderDate);
    }

    // Constructor 3: لجلب طلب واحد محدد بالـ ID والـ Email
    public OrdersWithItemsAndOrderingSpecification(int id, string email)
        : base(o => o.Id == id && o.BuyerEmail == email)
    {
        AddInclude(o => o.OrderItems);
        AddInclude(o => o.DeliveryMethod);
    }
}