using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;
using Nexus.Domain.Entities;
using System.Reflection;
using Nexus.Domain.Entities.OrderAggregate;

namespace Nexus.Infrastructure.Data;

public class StoreContext : DbContext
{
    // الـ Constructor ده لازمته إنه يستقبل الـ Connection String من الـ API
    public StoreContext(DbContextOptions<StoreContext> options) : base(options)
    {
    }

    // الـ DbSet هي الجداول اللي هتكون في الداتابيز
    public DbSet<Product> Products { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Brand> Brands { get; set; }



    // ضيف السطرين دول:
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
    public DbSet<DeliveryMethod> DeliveryMethods { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // السطر ده سحري: بيروح يدور في المشروع على أي كلاس 
        // بيعمل Implement لـ IEntityTypeConfiguration ويطبقه
        // ده أحسن بكتير من إننا نكتب كل الـ Configuration هنا والملف يكبر
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}