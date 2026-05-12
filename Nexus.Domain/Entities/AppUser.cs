using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Identity;

namespace Nexus.Domain.Entities;

public class AppUser : IdentityUser
{
    // الـ IdentityUser فيه (Email, PhoneNumber, UserName, PasswordHash) جاهزين
    // إحنا بنزود بس الحاجات الخاصة بمشروعنا
    public string DisplayName { get; set; } = null!;

    // ممكن نزود العنوان (Address) كجدول منفصل (علاقة 1 لـ 1)
    public Address? Address { get; set; }
}
