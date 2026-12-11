using AdminPanel.Services.DTOs;

namespace AdminPanel.Services.Interfaces;

public interface IProductService
{
    Task<ProductDto?> GetByIdAsync(int id);
    Task<PagedResult<ProductDto>> GetPagedAsync(
        int page, int pageSize, string? search, decimal? minPrice, decimal? maxPrice, string? sortBy);
    Task<ProductDto> CreateAsync(CreateProductDto dto);
    Task UpdateAsync(int id, CreateProductDto dto);
    Task DeleteAsync(int id);
}