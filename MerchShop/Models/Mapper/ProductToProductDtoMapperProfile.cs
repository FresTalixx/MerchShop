using AutoMapper;
using MerchShop.Models.DTO;

namespace MerchShop.Models.Mapper;

public class ProductToProductDtoMapperProfile : Profile
{
    public ProductToProductDtoMapperProfile()
    {
        CreateMap<Product, ProductDto>();
    }
}