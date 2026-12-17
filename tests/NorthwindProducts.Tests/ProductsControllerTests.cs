using Microsoft.AspNetCore.Mvc;
using Moq;
using NorthwindProducts.Api.Controllers;
using NorthwindProducts.Api.Dtos;
using NorthwindProducts.Api.Services;

namespace NorthwindProducts.Tests;

public class ProductsControllerTests
{
    private readonly Mock<IProductService> _service = new();
    private readonly ProductsController _controller;

    public ProductsControllerTests()
    {
        _controller = new ProductsController(_service.Object);
    }

    [Fact]
    public async Task GetProduct_WhenNotFound_ReturnsNotFound()
    {
        _service.Setup(s => s.GetProductAsync(999)).ReturnsAsync((ProductDto?)null);

        var result = await _controller.GetProduct(999);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task GetProduct_WhenFound_ReturnsOkWithProduct()
    {
        var product = new ProductDto { ProductId = 1, ProductName = "Chai" };
        _service.Setup(s => s.GetProductAsync(1)).ReturnsAsync(product);

        var result = await _controller.GetProduct(1);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Same(product, ok.Value);
    }

    [Fact]
    public async Task CreateProduct_ReturnsCreatedAtActionWithLocation()
    {
        var created = new ProductDto { ProductId = 13, ProductName = "Oolong Tea" };
        _service.Setup(s => s.CreateProductAsync(It.IsAny<CreateProductDto>())).ReturnsAsync(created);

        var result = await _controller.CreateProduct(new CreateProductDto());

        // 201 Created，並指向 GetProduct，讓 Location header 帶上新商品的網址
        var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(nameof(ProductsController.GetProduct), createdResult.ActionName);
        Assert.Equal(13, createdResult.RouteValues!["id"]);
    }

    [Fact]
    public async Task DiscontinueProduct_WhenNotFound_ReturnsNotFound()
    {
        _service.Setup(s => s.DiscontinueProductAsync(999)).ReturnsAsync(false);

        var result = await _controller.DiscontinueProduct(999);

        Assert.IsType<NotFoundResult>(result);
    }
}