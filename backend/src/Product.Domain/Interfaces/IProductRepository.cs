using Product.Domain.Entities;

namespace Product.Domain.Interfaces;

public interface IProductRepository
{
    Task<IEnumerable<ProductItem>> GetAllAsync();
    Task<(IReadOnlyList<ProductItem> Items, int TotalCount)> GetPagedAsync(
        string? searchTerm,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default);
    Task<ProductItem?> GetByIdAsync(int id);
    Task<ProductItem> AddAsync(ProductItem product);
    Task UpdateAsync(ProductItem product);
    Task DeleteAsync(int id);
}
