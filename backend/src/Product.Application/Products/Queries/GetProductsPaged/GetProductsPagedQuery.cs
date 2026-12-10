using MediatR;
using Product.Application.Common.Models;
using Product.Application.Products.DTOs;

namespace Product.Application.Products.Queries.GetProductsPaged;

public record GetProductsPagedQuery(
    string? SearchTerm = null,
    int PageNumber = 1,
    int PageSize = 10
) : IRequest<PagedResult<ProductDto>>;