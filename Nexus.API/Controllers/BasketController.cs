using Microsoft.AspNetCore.Mvc;
using Nexus.Domain.Entities;
using Nexus.Domain.Interfaces;

namespace Nexus.API.Controllers;

[Route("api/[controller]")] // التعديل الجوهري: لازم ده يكون موجود
[ApiController] // ده اللي كان بيشتكي
public class BasketController : BaseApiController
{
    private readonly IBasketRepository _basketRepository;

    public BasketController(IBasketRepository basketRepository)
    {
        _basketRepository = basketRepository;
    }

    [HttpGet]
    public async Task<ActionResult<CustomerBasket>> GetBasketById(string id)
    {
        var basket = await _basketRepository.GetBasketAsync(id);
        return Ok(basket ?? new CustomerBasket(id));
    }

    [HttpPost]
    public async Task<ActionResult<CustomerBasket>> UpdateBasket(CustomerBasket basket)
    {
        var updatedBasket = await _basketRepository.UpdateBasketAsync(basket);
        if (updatedBasket == null) return BadRequest("Problem updating basket");
        return Ok(updatedBasket);
    }

    [HttpDelete]
    public async Task DeleteBasket(string id)
    {
        await _basketRepository.DeleteBasketAsync(id);
    }
}