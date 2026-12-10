
using MediatR;
using Product.Application.Products.DTOs;
using Product.Domain.Entities;
using Product.Domain.Interfaces;

namespace Product.Application.Products.Commands.CreateProduct;

public class CreateProductCommandHandler(IProductRepository repository)
    : IRequestHandler<CreateProductCommand, ProductDto>
{
    public async Task<ProductDto> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var entity = new ProductItem
        {
            Name = request.Name.Trim(),
            Price = request.Price,
            Stock = request.Stock
        };

        var created = await repository.AddAsync(entity);
        return new ProductDto(created.Id, created.Name, created.Price, created.Stock);
    }
}
