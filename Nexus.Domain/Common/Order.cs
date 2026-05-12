using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


using Nexus.Domain.Common;

namespace Nexus.Domain.Entities.OrderAggregate;

public class Order : BaseEntity
{
    public Order() { } // للـ EF
    public Order(string buyerEmail, Address shipToAddress,
                 DeliveryMethod deliveryMethod, IReadOnlyList<OrderItem> orderItems,
                 decimal subtotal)
    {
        BuyerEmail = buyerEmail;
        ShipToAddress = shipToAddress;
        DeliveryMethod = deliveryMethod;
        OrderItems = orderItems;
        Subtotal = subtotal;
    }

    public string BuyerEmail { get; set; } = null!;
    public DateTime OrderDate { get; set; } = DateTime.UtcNow;
    public Address ShipToAddress { get; set; } = null!;
    public DeliveryMethod DeliveryMethod { get; set; } = null!;
    public IReadOnlyList<OrderItem> OrderItems { get; set; } = null!;
    public decimal Subtotal { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    public string? PaymentIntentId { get; set; } // للدفع الإلكتروني لاحقاً

    // ميثود لحساب الإجمالي (سؤال إنترفيو: إزاي بتعمل Computed Property)
    public decimal GetTotal() => Subtotal + DeliveryMethod.Price;
}