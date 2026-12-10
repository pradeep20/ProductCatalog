using MediatR;
using Product.Domain.Entities;
using Product.Domain.Interfaces;

namespace Product.Application.Products.Commands.UpdateProduct;

public class UpdateProductCommandHandler(IProductRepository repository)
    : IRequestHandler<UpdateProductCommand>
{
    public async Task Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        var entity = new ProductItem
        {
            Id = request.Id,
            Name = request.Name.Trim(),
            Price = request.Price,
            Stock = request.Stock
        };

        await repository.UpdateAsync(entity);
    }
}