using AutoMapper;
using MerchShop.Models.DTO;

namespace MerchShop.Models.Mapper;

public class ProductDtoToProductMapperProfile : Profile
{
    public ProductDtoToProductMapperProfile()
    {
        CreateMap<ProductDto, Product>()
            .ForMember(product => product.Id, options => options.Ignore())
            .ForMember(product => product.IsAvailable,
                options => options.MapFrom(dto => dto.IsAvailable ?? false));
    }
}   