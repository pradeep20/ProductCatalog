using Product.Application.Products.DTOs;
using Product.Domain.Entities;
using Product.Domain.Interfaces;

namespace Product.Application.Services;

public class ProductService(IProductRepository repository)
{
    public async Task<IEnumerable<ProductDto>> GetAllAsync() =>
        (await repository.GetAllAsync()).Select(p => new ProductDto(p.Id, p.Name, p.Price, p.Stock));

    public async Task<ProductDto?> GetByIdAsync(int id)
    {
        var p = await repository.GetByIdAsync(id);
        return p is null ? null : new ProductDto(p.Id, p.Name, p.Price, p.Stock);
    }

    public async Task<ProductDto> CreateAsync(CreateProductDto dto)
    {
        var entity = new ProductItem { Name = dto.Name, Price = dto.Price, Stock = dto.Stock };
        var created = await repository.AddAsync(entity);
        return new ProductDto(created.Id, created.Name, created.Price, created.Stock);
    }

    public async Task UpdateAsync(UpdateProductDto dto)
    {
        var entity = new ProductItem { Id = dto.Id, Name = dto.Name, Price = dto.Price, Stock = dto.Stock };
        await repository.UpdateAsync(entity);
    }

    public async Task DeleteAsync(int id) => await repository.DeleteAsync(id);
}
