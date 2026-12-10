using MediatR;
using Product.Application.Common.Models;
using Product.Application.Products.DTOs;
using Product.Domain.Interfaces;

namespace Product.Application.Products.Queries.GetProductsPaged;

public class GetProductsPagedQueryHandler(IProductRepository repository)
    : IRequestHandler<GetProductsPagedQuery, PagedResult<ProductDto>>
{
    public async Task<PagedResult<ProductDto>> Handle(
        GetProductsPagedQuery request, CancellationToken cancellationToken)
    {
        var pageNumber = Math.Max(1, request.PageNumber);
        var pageSize = Math.Clamp(request.PageSize, 1, 50);

        var (items, totalCount) = await repository.GetPagedAsync(
            request.SearchTerm, pageNumber, pageSize, cancellationToken);

        var dtos = items.Select(p => new ProductDto(p.Id, p.Name, p.Price, p.Stock));
        return new PagedResult<ProductDto>(dtos, totalCount, pageNumber, pageSize);
    }
}