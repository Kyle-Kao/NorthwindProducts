using NorthwindProducts.Api.Dtos;

namespace NorthwindProducts.Api.Services;

public interface IProductService
{
    Task<PagedResult<ProductDto>> GetProductsAsync(ProductQuery query);
    Task<ProductDto?> GetProductAsync(int id);
    Task<ProductDto> CreateProductAsync(CreateProductDto dto);
    Task<bool> UpdateProductAsync(int id, UpdateProductDto dto);
    Task<bool> DiscontinueProductAsync(int id);
    Task<IReadOnlyList<CategoryDto>> GetCategoriesAsync();
}