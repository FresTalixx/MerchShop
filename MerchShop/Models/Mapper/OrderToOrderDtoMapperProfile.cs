using AutoMapper;
using MerchShop.Models.DTO;

namespace MerchShop.Models.Mapper;

public class OrderToOrderDtoMapperProfile : Profile
{
    public OrderToOrderDtoMapperProfile()
    {
        CreateMap<Order, OrderDto>()
            .ForMember(dto => dto.TotalPrice, options => options.Ignore());

        CreateMap<OrderItem, OrderItemDto>()
            .ForMember(dto => dto.ProductName, options => options.MapFrom(item => item.Product.Name))
            .ForMember(dto => dto.TotalPrice, options => options.Ignore());
    }
}