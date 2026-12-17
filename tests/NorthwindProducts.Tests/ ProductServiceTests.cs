using Moq;
using NorthwindProducts.Api.Dtos;
using NorthwindProducts.Api.Exceptions;
using NorthwindProducts.Api.Models;
using NorthwindProducts.Api.Repositories;
using NorthwindProducts.Api.Services;

namespace NorthwindProducts.Tests;

public class ProductServiceTests
{
    private readonly Mock<IProductRepository> _repository = new();
    private readonly ProductService _service;

    public ProductServiceTests()
    {
        // 用假的 Repository 建立 Service，不連資料庫
        _service = new ProductService(_repository.Object);
    }

    [Fact]
    public async Task CreateProduct_WhenCategoryNotExists_ThrowsBusinessRuleException()
    {
        // Arrange：設定分類 99 不存在
        _repository.Setup(r => r.CategoryExistsAsync(99)).ReturnsAsync(false);
        var dto = new CreateProductDto { ProductName = "Test", CategoryId = 99, UnitPrice = 10, UnitsInStock = 1 };

        // Act & Assert：應該拋出例外
        await Assert.ThrowsAsync<BusinessRuleException>(() => _service.CreateProductAsync(dto));

        // 而且不能新增任何資料
        _repository.Verify(r => r.AddAsync(It.IsAny<Product>()), Times.Never);
    }

    [Fact]
    public async Task CreateProduct_WithValidData_TrimsNameAndAddsProduct()
    {
        // Arrange
        _repository.Setup(r => r.CategoryExistsAsync(1)).ReturnsAsync(true);
        _repository.Setup(r => r.AddAsync(It.IsAny<Product>())).ReturnsAsync(13);
        _repository.Setup(r => r.GetByIdAsync(13))
            .ReturnsAsync(new ProductDto { ProductId = 13, ProductName = "Oolong Tea" });

        var dto = new CreateProductDto { ProductName = "  Oolong Tea  ", CategoryId = 1, UnitPrice = 15.5m, UnitsInStock = 100 };

        // Act
        var result = await _service.CreateProductAsync(dto);

        // Assert：回傳新商品；名稱前後空白被去除；新商品預設不是下架狀態
        Assert.Equal(13, result.ProductId);
        _repository.Verify(r => r.AddAsync(It.Is<Product>(p =>
            p.ProductName == "Oolong Tea" && !p.Discontinued)), Times.Once);
    }

    [Fact]
    public async Task UpdateProduct_WhenProductNotExists_ReturnsFalseWithoutUpdating()
    {
        _repository.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((ProductDto?)null);
        var dto = new UpdateProductDto { ProductName = "Test", CategoryId = 1, UnitPrice = 10, UnitsInStock = 1 };

        var result = await _service.UpdateProductAsync(999, dto);

        Assert.False(result);
        _repository.Verify(r => r.UpdateAsync(It.IsAny<Product>()), Times.Never);
    }

    [Fact]
    public async Task DiscontinueProduct_UsesSoftDelete()
    {
        _repository.Setup(r => r.DiscontinueAsync(1)).ReturnsAsync(true);

        var result = await _service.DiscontinueProductAsync(1);

        // 下架是呼叫 DiscontinueAsync（把 Discontinued 設為 true），不是真的刪除
        Assert.True(result);
        _repository.Verify(r => r.DiscontinueAsync(1), Times.Once);
    }
}