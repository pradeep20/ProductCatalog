using MediatR;

namespace Product.Application.Products.Commands.DeleteProduct;

public record DeleteProductCommand(int Id) : IRequest;