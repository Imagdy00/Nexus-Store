using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Nexus.Domain.Entities.OrderAggregate;

namespace Nexus.Infrastructure.Data.Config;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        // 1. العنوان "مملوك" للطلب (Owned Entity)
        builder.OwnsOne(o => o.ShipToAddress, a => { a.WithOwner(); });

        // 2. تحويل الـ Enum لنص
        builder.Property(s => s.Status)
            .HasConversion(
                o => o.ToString(),
                o => (OrderStatus)Enum.Parse(typeof(OrderStatus), o)
            );

        // 3. علاقة الـ Order بالـ OrderItems
        builder.HasMany(o => o.OrderItems).WithOne().OnDelete(DeleteBehavior.Cascade);
    }
}

// ضيف الكلاس ده في نفس الملف أو في ملف منفصل في فولدر الـ Config
public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        // السطر ده هو "حل المشكلة"
        // بنقول للـ EF إن الـ ItemOrdered هو جزء من الـ OrderItem وليس جدول منفصل
        builder.OwnsOne(i => i.ItemOrdered, io => { io.WithOwner(); });

        builder.Property(i => i.Price)
            .HasColumnType("decimal(18,2)");
    }
}