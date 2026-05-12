using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Nexus.API.Dtos;
using Nexus.API.Errors;
using Nexus.API.Extensions;
using Nexus.Domain.Entities.OrderAggregate;
using Nexus.Domain.Interfaces;
namespace Nexus.API.Controllers;
[Authorize]
public class OrdersController : BaseApiController
{
    private readonly IOrderService _orderService;
    private readonly IMapper _mapper;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEmailService _emailService; // 1. حقن خدمة الإيميل
    public OrdersController(IOrderService orderService, IMapper mapper, IUnitOfWork unitOfWork, IEmailService emailService)
    {
        _orderService = orderService;
        _mapper = mapper;
        _unitOfWork = unitOfWork;
        _emailService = emailService;
    }

    [HttpPost]
    public async Task<ActionResult<OrderToReturnDto>> CreateOrder(OrderDto orderDto)
    {
        var email = User.RetrieveEmailFromPrincipal();

        var address = _mapper.Map<AddressDto, Nexus.Domain.Entities.OrderAggregate.Address>(orderDto.ShipToAddress);

        var order = await _orderService.CreateOrderAsync(email, orderDto.DeliveryMethodId, orderDto.BasketId, address);

        if (order == null) return BadRequest(new ApiResponse(400, "Problem creating order"));

        return Ok(_mapper.Map<OrderToReturnDto>(order));
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<OrderToReturnDto>>> GetOrdersForUser()
    {
        var email = User.RetrieveEmailFromPrincipal();
        var orders = await _orderService.GetOrdersForUserAsync(email);
        return Ok(_mapper.Map<IReadOnlyList<OrderToReturnDto>>(orders));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<OrderToReturnDto>> GetOrderByIdForUser(int id)
    {
        var email = User.RetrieveEmailFromPrincipal();
        var order = await _orderService.GetOrderByIdAsync(id, email);
        if (order == null) return NotFound(new ApiResponse(404));
        return Ok(_mapper.Map<OrderToReturnDto>(order));
    }

    [HttpGet("deliveryMethods")]
    public async Task<ActionResult<IReadOnlyList<DeliveryMethod>>> GetDeliveryMethods()
    {
        return Ok(await _orderService.GetDeliveryMethodsAsync());
    }

    [HttpPut("{id}/pay")]
    public async Task<ActionResult<OrderToReturnDto>> UpdateOrderToPaid(int id)
    {
        var email = User.RetrieveEmailFromPrincipal();

        var order = await _orderService.GetOrderByIdAsync(id, email);

        if (order == null) return NotFound(new ApiResponse(404, "Order not found"));

        if (order.BuyerEmail != email) return Unauthorized(new ApiResponse(401, "Not authorized to update this order"));

        order.Status = OrderStatus.PaymentReceived;

        _unitOfWork.Repository<Order>().Update(order);
        var result = await _unitOfWork.Complete();

        if (result <= 0) return BadRequest(new ApiResponse(400, "Problem updating order status"));

        // 2. إرسال فاتورة التأكيد للإيميل بعد الدفع
        var invoiceBody = $@"
        <div style='font-family: Arial; padding: 20px;'>
            <h2 style='color: #198754;'>Payment Successful!</h2>
            <p>Dear Customer,</p>
            <p>We have successfully received your payment of <strong>${order.GetTotal()}</strong> for Order <strong>#{order.Id}</strong>.</p>
            <p>Your order is currently being processed and will be shipped via {order.DeliveryMethod.ShortName} soon.</p>
            <p>Thank you for shopping at NEXUS.</p>
        </div>";

        _ = _emailService.SendEmailAsync(order.BuyerEmail, $"Order #{order.Id} Confirmation - NEXUS", invoiceBody);

        return Ok(_mapper.Map<OrderToReturnDto>(order));
    }
}