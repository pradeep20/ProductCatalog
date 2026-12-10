using MediatR;
using Product.Application.Products.DTOs;
using Product.Application.Products.Queries.GetProductById;
using Product.Domain.Interfaces;

public class GetProductByIdQueryHandler(IProductRepository repository)
    : IRequestHandler<GetProductByIdQuery, ProductDto?>
{
    public async Task<ProductDto?> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        var p = await repository.GetByIdAsync(request.Id);
        return p is null ? null : new ProductDto(p.Id, p.Name, p.Price, p.Stock);
    }
}