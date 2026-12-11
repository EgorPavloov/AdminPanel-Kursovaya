using AdminPanel.Data;
namespace AdminPanel.Repositories.Interfaces;

public interface IProductRepository
{
    Task<Product?> GetByIdAsync(int id);
    Task<(List<Product> Items, int TotalCount)> GetPagedAsync(
        int page, int pageSize, string? search, decimal? minPrice, decimal? maxPrice, string? sortBy);
    Task AddAsync(Product product);
    void Update(Product product);
    void Delete(Product product);
    Task SaveChangesAsync();
}