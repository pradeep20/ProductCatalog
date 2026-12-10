// UpdateProductCommand.cs
using MediatR;

namespace Product.Application.Products.Commands.UpdateProduct;

public record UpdateProductCommand(int Id, string Name, decimal Price, int Stock) : IRequest;
