using Microsoft.EntityFrameworkCore;
using NorthwindProducts.Api.Data;
using NorthwindProducts.Api.Dtos;
using NorthwindProducts.Api.Models;

namespace NorthwindProducts.Api.Repositories;

public class EfProductRepository : IProductRepository
{
    private readonly AppDbContext _db;

    public EfProductRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<PagedResult<ProductDto>> GetPagedAsync(ProductQuery query)
    {
        // AsNoTracking：只讀取、不修改，不需要變更追蹤，效能較好
        var products = _db.Products.AsNoTracking().AsQueryable();

        if (!query.IncludeDiscontinued)
            products = products.Where(p => !p.Discontinued);

        if (query.CategoryId.HasValue)
            products = products.Where(p => p.CategoryId == query.CategoryId.Value);

        if (!string.IsNullOrWhiteSpace(query.Keyword))
        {
            var keyword = query.Keyword.Trim();
            products = products.Where(p => p.ProductName.Contains(keyword));
        }

        var totalCount = await products.CountAsync();

        var items = await products
            .OrderBy(p => p.ProductId)                     // 分頁前一定要先排序
            .Skip((query.Page - 1) * query.PageSize)       // 跳過前面幾頁
            .Take(query.PageSize)                          // 取這一頁的筆數
            .Select(p => new ProductDto
            {
                ProductId = p.ProductId,
                ProductName = p.ProductName,
                CategoryId = p.CategoryId,
                CategoryName = p.Category!.CategoryName,
                QuantityPerUnit = p.QuantityPerUnit,
                UnitPrice = p.UnitPrice,
                UnitsInStock = p.UnitsInStock,
                Discontinued = p.Discontinued
            })
            .ToListAsync();

        return new PagedResult<ProductDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = query.Page,
            PageSize = query.PageSize
        };
    }

    public async Task<ProductDto?> GetByIdAsync(int id)
    {
        return await _db.Products
            .AsNoTracking()
            .Where(p => p.ProductId == id)
            .Select(p => new ProductDto
            {
                ProductId = p.ProductId,
                ProductName = p.ProductName,
                CategoryId = p.CategoryId,
                CategoryName = p.Category!.CategoryName,
                QuantityPerUnit = p.QuantityPerUnit,
                UnitPrice = p.UnitPrice,
                UnitsInStock = p.UnitsInStock,
                Discontinued = p.Discontinued
            })
            .FirstOrDefaultAsync();
    }

    public async Task<bool> CategoryExistsAsync(int categoryId)
    {
        return await _db.Categories.AnyAsync(c => c.CategoryId == categoryId);
    }

    public async Task<int> AddAsync(Product product)
    {
        _db.Products.Add(product);
        await _db.SaveChangesAsync();
        return product.ProductId;   // 儲存後 EF 會自動填入資料庫產生的 Id
    }

    public async Task<bool> UpdateAsync(Product product)
    {
        var existing = await _db.Products.FindAsync(product.ProductId);
        if (existing is null) return false;

        existing.ProductName = product.ProductName;
        existing.CategoryId = product.CategoryId;
        existing.QuantityPerUnit = product.QuantityPerUnit;
        existing.UnitPrice = product.UnitPrice;
        existing.UnitsInStock = product.UnitsInStock;
        existing.Discontinued = product.Discontinued;

        // EF 有變更追蹤，只會更新有變動的欄位
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DiscontinueAsync(int id)
    {
        var existing = await _db.Products.FindAsync(id);
        if (existing is null) return false;

        // 軟刪除：不真的刪除資料，只標記為下架
        existing.Discontinued = true;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<IReadOnlyList<CategoryDto>> GetCategoriesAsync()
    {
        return await _db.Categories
            .AsNoTracking()
            .OrderBy(c => c.CategoryId)
            .Select(c => new CategoryDto
            {
                CategoryId = c.CategoryId,
                CategoryName = c.CategoryName,
                Description = c.Description
            })
            .ToListAsync();
    }
}