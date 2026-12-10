using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Product.Api.Controllers;
using Product.Application.Products.Commands.CreateProduct;
using Product.Application.Products.DTOs;
using Product.Application.Products.Queries.GetProductById;

namespace Product.UnitTests.WebApi.Controllers;

public class ProductsControllerTests
{
    private readonly Mock<ISender> _mockSender;
    private readonly ProductsController _controller;

    public ProductsControllerTests()
    {
        _mockSender = new Mock<ISender>();
        _controller = new ProductsController(_mockSender.Object);
    }

    [Fact]
    public async Task Create_ValidRequest_ReturnsCreatedAtAction()
    {
        // Arrange
        var command = new CreateProductCommand("USB-C Hub", 45.00m, 20);
        var createdProduct = new ProductDto(101, command.Name, command.Price, command.Stock);
        _mockSender
            .Setup(s => s.Send(command, It.IsAny<CancellationToken>()))
            .ReturnsAsync(createdProduct);

        // Act
        var actionResult = await _controller.Create(command);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(actionResult.Result);
        Assert.Equal(nameof(ProductsController.GetById), createdResult.ActionName);
        Assert.Equal(101, createdResult.RouteValues?["id"]);
        Assert.Equal(createdProduct, createdResult.Value);
    }

    [Fact]
    public async Task GetById_NonExistentId_ReturnsNotFound()
    {
        // Arrange
        _mockSender
            .Setup(s => s.Send(It.Is<GetProductByIdQuery>(q => q.Id == 999), It.IsAny<CancellationToken>()))
            .ReturnsAsync((ProductDto?)null);

        // Act
        var result = await _controller.GetById(999);

        // Assert
        Assert.IsType<NotFoundResult>(result.Result);
    }
}
