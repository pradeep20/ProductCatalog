using MediatR;
using Product.Domain.Interfaces;

namespace Product.Application.Products.Commands.DeleteProduct;

public class DeleteProductCommandHandler(IProductRepository repository)
    : IRequestHandler<DeleteProductCommand>
{
    public async Task Handle(DeleteProductCommand request, CancellationToken cancellationToken)
        => await repository.DeleteAsync(request.Id);
}