using MediatR;
using Product.Application.Products.DTOs;

namespace Product.Application.Products.Commands.CreateProduct;

public record CreateProductCommand(string Name, decimal Price, int Stock) : IRequest<ProductDto>;
