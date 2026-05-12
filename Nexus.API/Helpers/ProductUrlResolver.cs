using AutoMapper;
using Microsoft.Extensions.Configuration;
using Nexus.API.Dtos;
using Nexus.Domain.Entities;

namespace Nexus.API.Helpers;

public class ProductUrlResolver : IValueResolver<Product, ProductToReturnDto, string>
{
    private readonly IConfiguration _config;
    public ProductUrlResolver(IConfiguration config)
    {
        _config = config;
    }

    public string Resolve(Product source, ProductToReturnDto destination, string destMember, ResolutionContext context)
    {
        // سحب الرابط مع وضع قيمة افتراضية لو مش موجود عشان م يضربش 500
        var baseUrl = _config["ApiUrl"] ?? "";

        if (!string.IsNullOrEmpty(source.PictureUrl))
        {
            return baseUrl + source.PictureUrl;
        }

        return null!;
    }
}