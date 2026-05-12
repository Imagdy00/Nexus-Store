using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Nexus.Domain.Entities;

namespace Nexus.Infrastructure.Data;

public class AppIdentityDbContext : IdentityDbContext<AppUser>
{
    public AppIdentityDbContext(DbContextOptions<AppIdentityDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        // هنا بنقول للـ EF إن فيه علاقة 1 لـ 1 بين المستخدم وعنوانه
        builder.Entity<Address>().HasOne(a => a.AppUser).WithOne(u => u.Address).HasForeignKey<Address>(a => a.AppUserId);
    }
}