using AutoMapper;
using MerchShop.Models.DTO;

namespace MerchShop.Models.Mapper;

public class OrderDtoToOrderMapperProfile : Profile
{
    public OrderDtoToOrderMapperProfile()
    {
        CreateMap<CreateOrderDto, Order>()
            .ForMember(order => order.Id, options => options.Ignore())
            .ForMember(order => order.Items, options => options.Ignore());
    }
}