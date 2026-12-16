using NorthwindProducts.Api.Dtos;
using NorthwindProducts.Api.Exceptions;
using NorthwindProducts.Api.Models;
using NorthwindProducts.Api.Repositories;

namespace NorthwindProducts.Api.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _repository;

    // 只依賴介面，不知道底層是 EF 還是 Dapper
    public ProductService(IProductRepository repository)
    {
        _repository = repository;
    }

    public Task<PagedResult<ProductDto>> GetProductsAsync(ProductQuery query)
        => _repository.GetPagedAsync(query);

    public Task<ProductDto?> GetProductAsync(int id)
        => _repository.GetByIdAsync(id);

    public async Task<ProductDto> CreateProductAsync(CreateProductDto dto)
    {
        await EnsureCategoryExistsAsync(dto.CategoryId);

        var product = new Product
        {
            ProductName = dto.ProductName.Trim(),
            CategoryId = dto.CategoryId,
            QuantityPerUnit = dto.QuantityPerUnit?.Trim(),
            UnitPrice = dto.UnitPrice,
            UnitsInStock = dto.UnitsInStock,
            Discontinued = false
        };

        var id = await _repository.AddAsync(product);
        return (await _repository.GetByIdAsync(id))!;
    }

    public async Task<bool> UpdateProductAsync(int id, UpdateProductDto dto)
    {
        // 先確認商品存在（找不到回 404），再檢查分類（不存在回 400）
        if (await _repository.GetByIdAsync(id) is null) return false;

        await EnsureCategoryExistsAsync(dto.CategoryId);

        var product = new Product
        {
            ProductId = id,
            ProductName = dto.ProductName.Trim(),
            CategoryId = dto.CategoryId,
            QuantityPerUnit = dto.QuantityPerUnit?.Trim(),
            UnitPrice = dto.UnitPrice,
            UnitsInStock = dto.UnitsInStock,
            Discontinued = dto.Discontinued
        };

        return await _repository.UpdateAsync(product);
    }

    public Task<bool> DiscontinueProductAsync(int id)
        => _repository.DiscontinueAsync(id);

    public Task<IReadOnlyList<CategoryDto>> GetCategoriesAsync()
        => _repository.GetCategoriesAsync();

    private async Task EnsureCategoryExistsAsync(int categoryId)
    {
        if (!await _repository.CategoryExistsAsync(categoryId))
            throw new BusinessRuleException($"分類 {categoryId} 不存在");
    }
}