using AutoMapper;
using Nexus.API.Dtos;
using Nexus.API.Helpers;
using Nexus.Domain.Entities;
using Nexus.Domain.Entities.OrderAggregate;

namespace Nexus.API.Helpers;

public class MappingProfiles : Profile
{
    public MappingProfiles()
    {
        CreateMap<Product, ProductToReturnDto>()
            // استخدمنا ?. لضمان عدم حدوث NullReferenceException لو البراند ناقص
            .ForMember(d => d.BrandName, o => o.MapFrom(s => s.Brand != null ? s.Brand.Name : null))
            .ForMember(d => d.CategoryName, o => o.MapFrom(s => s.Category != null ? s.Category.Name : null))
            .ForMember(d => d.PictureUrl, o => o.MapFrom<ProductUrlResolver>());

        CreateMap<Nexus.Domain.Entities.Address, AddressDto>().ReverseMap();
        CreateMap<Nexus.Domain.Entities.OrderAggregate.Address, AddressDto>().ReverseMap();

        CreateMap<Order, OrderToReturnDto>()
            .ForMember(d => d.DeliveryMethod, o => o.MapFrom(s => s.DeliveryMethod != null ? s.DeliveryMethod.ShortName : null))
            .ForMember(d => d.ShippingPrice, o => o.MapFrom(s => s.DeliveryMethod != null ? s.DeliveryMethod.Price : 0));

        CreateMap<OrderItem, OrderItemDto>()
            .ForMember(d => d.ProductId, o => o.MapFrom(s => s.ItemOrdered.ProductItemId))
            .ForMember(d => d.ProductName, o => o.MapFrom(s => s.ItemOrdered.ProductName))
            .ForMember(d => d.PictureUrl, o => o.MapFrom<OrderItemUrlResolver>());
    }
}