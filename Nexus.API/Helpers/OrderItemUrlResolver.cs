using AutoMapper;
using Microsoft.Extensions.Configuration;
using Nexus.API.Dtos;
using Nexus.Domain.Entities.OrderAggregate;

namespace Nexus.API.Helpers;

public class OrderItemUrlResolver : IValueResolver<OrderItem, OrderItemDto, string>
{
    private readonly IConfiguration _config;
    public OrderItemUrlResolver(IConfiguration config)
    {
        _config = config;
    }

    public string Resolve(OrderItem source, OrderItemDto destination, string destMember, ResolutionContext context)
    {
        var baseUrl = _config["ApiUrl"];

        if (!string.IsNullOrEmpty(source.ItemOrdered.PictureUrl))
        {
            return !string.IsNullOrEmpty(baseUrl) ? baseUrl + source.ItemOrdered.PictureUrl : source.ItemOrdered.PictureUrl;
        }

        return null!;
    }
}