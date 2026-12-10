using Moq;
using Product.Application.Products.Queries.GetProductsPaged;
using Product.Domain.Entities;
using Product.Domain.Interfaces;

namespace Product.UnitTests.Application.Products.Queries;

public class GetProductsPagedQueryHandlerTests
{
    [Fact]
    public async Task Handle_ValidQuery_MapsItemsAndReturnsPagingMetadata()
    {
        var repository = new Mock<IProductRepository>();
        var products = new List<ProductItem>
        {
            new() { Id = 3, Name = "Keyboard", Price = 79.99m, Stock = 12 },
            new() { Id = 4, Name = "Mouse", Price = 29.50m, Stock = 25 }
        };
        using var cancellationSource = new CancellationTokenSource();
        var cancellationToken = cancellationSource.Token;

        repository
            .Setup(r => r.GetPagedAsync("wireless", 2, 5, cancellationToken))
            .ReturnsAsync(((IReadOnlyList<ProductItem>)products, 12));

        var handler = new GetProductsPagedQueryHandler(repository.Object);
        var result = await handler.Handle(
            new GetProductsPagedQuery("wireless", 2, 5), cancellationToken);

        Assert.Equal(12, result.TotalCount);
        Assert.Equal(2, result.PageNumber);
        Assert.Equal(5, result.PageSize);
        Assert.Equal(3, result.TotalPages);
        Assert.True(result.HasPreviousPage);
        Assert.True(result.HasNextPage);
        Assert.Collection(
            result.Items,
            item =>
            {
                Assert.Equal(3, item.Id);
                Assert.Equal("Keyboard", item.Name);
                Assert.Equal(79.99m, item.Price);
                Assert.Equal(12, item.Stock);
            },
            item =>
            {
                Assert.Equal(4, item.Id);
                Assert.Equal("Mouse", item.Name);
                Assert.Equal(29.50m, item.Price);
                Assert.Equal(25, item.Stock);
            });
        repository.Verify(r => r.GetPagedAsync("wireless", 2, 5, cancellationToken), Times.Once);
    }

    [Theory]
    [InlineData(0, 0, 1, 1)]
    [InlineData(-5, 100, 1, 50)]
    [InlineData(3, 75, 3, 50)]
    public async Task Handle_InvalidPagingValues_ClampsValuesBeforeCallingRepository(
        int requestedPageNumber,
        int requestedPageSize,
        int expectedPageNumber,
        int expectedPageSize)
    {
        var repository = new Mock<IProductRepository>();
        repository
            .Setup(r => r.GetPagedAsync(null, expectedPageNumber, expectedPageSize, It.IsAny<CancellationToken>()))
            .ReturnsAsync(((IReadOnlyList<ProductItem>)Array.Empty<ProductItem>(), 0));

        var handler = new GetProductsPagedQueryHandler(repository.Object);
        var result = await handler.Handle(
            new GetProductsPagedQuery(null, requestedPageNumber, requestedPageSize),
            CancellationToken.None);

        Assert.Equal(expectedPageNumber, result.PageNumber);
        Assert.Equal(expectedPageSize, result.PageSize);
        Assert.Empty(result.Items);
        repository.Verify(
            r => r.GetPagedAsync(null, expectedPageNumber, expectedPageSize, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Handle_LastPage_SetsPageNavigationFlagsCorrectly()
    {
        var repository = new Mock<IProductRepository>();
        repository
            .Setup(r => r.GetPagedAsync(null, 2, 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(((IReadOnlyList<ProductItem>)Array.Empty<ProductItem>(), 11));

        var handler = new GetProductsPagedQueryHandler(repository.Object);
        var result = await handler.Handle(
            new GetProductsPagedQuery(PageNumber: 2, PageSize: 10),
            CancellationToken.None);

        Assert.Equal(2, result.TotalPages);
        Assert.True(result.HasPreviousPage);
        Assert.False(result.HasNextPage);
    }
}
