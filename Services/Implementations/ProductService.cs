using AdminPanel.Data;
using AdminPanel.Repositories.Interfaces;
using AdminPanel.Services.DTOs;
using AdminPanel.Services.Interfaces;
using AutoMapper;
using Microsoft.Extensions.Logging;

namespace AdminPanel.Services.Implementations;

public class ProductService : IProductService
{
    private readonly IProductRepository _repo;
    private readonly IMapper _mapper;
    private readonly ILogger<ProductService> _logger;

    public ProductService(IProductRepository repo, IMapper mapper, ILogger<ProductService> logger)
    {
        _repo = repo;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<ProductDto?> GetByIdAsync(int id)
    {
        var product = await _repo.GetByIdAsync(id);
        return product == null ? null : _mapper.Map<ProductDto>(product);
    }

    public async Task<PagedResult<ProductDto>> GetPagedAsync(
        int page, int pageSize, string? search, decimal? minPrice, decimal? maxPrice, string? sortBy)
    {
        var (items, total) = await _repo.GetPagedAsync(page, pageSize, search, minPrice, maxPrice, sortBy);
        _logger.LogInformation("Получено {Count} продуктов со страницы {Page}", items.Count, page);

        return new PagedResult<ProductDto>
        {
            Items = _mapper.Map<List<ProductDto>>(items),
            TotalCount = total,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<ProductDto> CreateAsync(CreateProductDto dto)
    {
        var product = _mapper.Map<Product>(dto);
        await _repo.AddAsync(product);
        await _repo.SaveChangesAsync();
        _logger.LogInformation("Создан продукт {Name} с Id {Id}", product.Name, product.Id);
        return _mapper.Map<ProductDto>(product);
    }

    public async Task UpdateAsync(int id, CreateProductDto dto)
    {
        var product = await _repo.GetByIdAsync(id);
        if (product == null) throw new KeyNotFoundException("Продукт не найден");

        product.Name = dto.Name;
        product.Price = dto.Price;
        _repo.Update(product);
        await _repo.SaveChangesAsync();
        _logger.LogInformation("Обновлён продукт с Id {Id}", id);
    }

    public async Task DeleteAsync(int id)
    {
        var product = await _repo.GetByIdAsync(id);
        if (product == null) throw new KeyNotFoundException("Продукт не найден");

        _repo.Delete(product);
        await _repo.SaveChangesAsync();
        _logger.LogInformation("Удалён продукт с Id {Id}", id);
    }
}