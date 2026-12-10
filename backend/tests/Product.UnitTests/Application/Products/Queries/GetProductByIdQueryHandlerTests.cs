using Moq;
using Product.Application.Products.Queries.GetProductById;
using Product.Domain.Entities;
using Product.Domain.Interfaces;

namespace Product.UnitTests.Application.Products.Queries;

public class GetProductByIdQueryHandlerTests
{
    private readonly Mock<IProductRepository> _mockRepo;
    private readonly GetProductByIdQueryHandler _handler;

    public GetProductByIdQueryHandlerTests()
    {
        _mockRepo = new Mock<IProductRepository>();
        _handler = new GetProductByIdQueryHandler(_mockRepo.Object);
    }

    [Fact]
    public async Task Handle_ExistingProductId_ReturnsProductDto()
    {
        // Arrange
        var productId = 1;
        var product = new ProductItem
        {
            Id = productId,
            Name = "Wireless Headphones",
            Price = 199.99m,
            Stock = 15
        };

        _mockRepo
            .Setup(r => r.GetByIdAsync(productId))
            .ReturnsAsync(product);

        var query = new GetProductByIdQuery(productId);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(productId, result.Id);
        Assert.Equal("Wireless Headphones", result.Name);
        Assert.Equal(199.99m, result.Price);
        _mockRepo.Verify(r => r.GetByIdAsync(productId), Times.Once);
    }

    [Fact]
    public async Task Handle_NonExistentProductId_ReturnsNull()
    {
        // Arrange
        var productId = 999;
        _mockRepo
            .Setup(r => r.GetByIdAsync(productId))
            .ReturnsAsync((ProductItem?)null);

        var query = new GetProductByIdQuery(productId);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.Null(result);
        _mockRepo.Verify(r => r.GetByIdAsync(productId), Times.Once);
    }
}
