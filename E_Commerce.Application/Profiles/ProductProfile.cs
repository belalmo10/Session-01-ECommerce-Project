using AutoMapper;
using E_Commerce.Application.DTOs.Products;
using E_Commerce.Domain.Entities.Products;

namespace E_Commerce.Application.Profiles
{
    internal class ProductProfile : Profile
    {
        public ProductProfile()
        {
            CreateMap<ProductBrand , BrandDto>();
            CreateMap<ProductType , TypeDto>();
            CreateMap<Product , ProductDto>()
                .ForMember(des => des.ProductBrand , opt => opt.MapFrom(src => src.ProductBrand.Name))
                .ForMember(des => des.ProductType , opt => opt.MapFrom(src => src.ProductType.Name))
                .ForMember(des => des.PictureUrl , opt => opt.MapFrom<PictureUrlResolver>());
        }
    }
}
