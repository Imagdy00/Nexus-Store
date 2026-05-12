using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Nexus.Domain.Entities;

namespace Nexus.Infrastructure.Data.Config;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.Property(p => p.Id).IsRequired();
        builder.Property(p => p.Name).IsRequired().HasMaxLength(100);
        builder.Property(p => p.Description).IsRequired().HasMaxLength(500);

        // مهم جداً للـ Decimal عشان نحدد الدقة
        builder.Property(p => p.Price).HasColumnType("decimal(18,2)");

        // تحديد العلاقات (إختياري لأن EF بيفهمها لوحده بس يفضل كتابتها للوضوح)
        builder.HasOne(b => b.Brand)
               .WithMany()
               .HasForeignKey(p => p.BrandId);

        builder.HasOne(c => c.Category)
               .WithMany()
               .HasForeignKey(p => p.CategoryId);
    }
}