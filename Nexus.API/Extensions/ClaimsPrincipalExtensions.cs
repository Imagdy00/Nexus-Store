using System.Security.Claims;

namespace Nexus.API.Extensions;

public static class ClaimsPrincipalExtensions
{
    // دي ميثود بنزودها على الكلاس الجاهز ClaimsPrincipal
    public static string RetrieveEmailFromPrincipal(this ClaimsPrincipal user)
    {
        // بنروح ندور جوه التوكن على الـ Claim اللي نوعه Email
        return user.FindFirstValue(ClaimTypes.Email)!;
    }
}