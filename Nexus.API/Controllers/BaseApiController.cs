using Microsoft.AspNetCore.Mvc;
namespace Nexus.API.Controllers;
[ApiController] // بتقول للدوت نت: ده مش ويب سايت عادي، ده API (بيرجع JSON)
[Route("api/[controller]")] // المسار هيكون api/اسم-الكنترولر
public class BaseApiController : ControllerBase
{
}