using NorthwindProducts.Api.Dtos;
using NorthwindProducts.Api.Models;

namespace NorthwindProducts.Api.Repositories;

public interface IProductRepository
{
    Task<PagedResult<ProductDto>> GetPagedAsync(ProductQuery query);
    Task<ProductDto?> GetByIdAsync(int id);
    Task<bool> CategoryExistsAsync(int categoryId);
    Task<int> AddAsync(Product product);
    Task<bool> UpdateAsync(Product product);
    Task<bool> DiscontinueAsync(int id);
    Task<IReadOnlyList<CategoryDto>> GetCategoriesAsync();
}