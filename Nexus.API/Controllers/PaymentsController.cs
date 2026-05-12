using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Nexus.API.Errors;
using Nexus.Domain.Entities;
using Nexus.Domain.Interfaces;

namespace Nexus.API.Controllers;

public class PaymentsController : BaseApiController
{
    private readonly IPaymentService _paymentService;
    private readonly ILogger<PaymentsController> _logger;

    public PaymentsController(IPaymentService paymentService, ILogger<PaymentsController> logger)
    {
        _paymentService = paymentService;
        _logger = logger;
    }

    // إنشاء أو تحديث عملية الدفع (Payment Intent)
    [Authorize]
    [HttpPost("{basketId}")]
    public async Task<ActionResult<CustomerBasket>> CreateOrUpdatePaymentIntent(string basketId)
    {
        var basket = await _paymentService.CreateOrUpdatePaymentIntent(basketId);

        if (basket == null) return BadRequest(new ApiResponse(400, "Problem with your basket"));

        return basket;
    }

    // ملاحظة للإنترفيو: هنا بنحتاج ميثود للـ Webhooks 
    // عشان نحدث حالة الأوردر لـ "Payment Received" لما Stripe يأكد الدفع.
    // بس دي خطوة متقدمة ممكن نخليها للـ Production.
}