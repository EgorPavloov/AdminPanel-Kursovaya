using AdminPanel.Data;
using AdminPanel.Services.DTOs;
using AutoMapper;

namespace AdminPanel.Services.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Product -> ProductDto (когда отдаём клиенту)
        CreateMap<Product, ProductDto>();

        // CreateProductDto -> Product (когда создаём новый продукт)
        CreateMap<CreateProductDto, Product>();
    }
}