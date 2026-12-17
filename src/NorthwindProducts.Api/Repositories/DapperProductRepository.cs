using Dapper;
using Microsoft.Data.SqlClient;
using NorthwindProducts.Api.Dtos;
using NorthwindProducts.Api.Models;

namespace NorthwindProducts.Api.Repositories;

public class DapperProductRepository : IProductRepository
{
    private readonly string _connectionString;

    public DapperProductRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("找不到連線字串 DefaultConnection");
    }

    // 每次操作建立新的連線，用完自動關閉（連線池會重複使用實際的連線）
    private SqlConnection CreateConnection() => new(_connectionString);

    // 共用的查詢欄位：Products JOIN Categories，取得分類名稱
    private const string SelectProductSql = """
        SELECT p.ProductId, p.ProductName, p.CategoryId, c.CategoryName,
               p.QuantityPerUnit, p.UnitPrice, p.UnitsInStock, p.Discontinued
        FROM Products p
        INNER JOIN Categories c ON c.CategoryId = p.CategoryId
        """;

    public async Task<PagedResult<ProductDto>> GetPagedAsync(ProductQuery query)
    {
        // 條件字串都是寫死的，使用者輸入的值一律用 @參數 傳入，避免 SQL injection
        var conditions = new List<string>();
        var parameters = new DynamicParameters();

        if (!query.IncludeDiscontinued)
            conditions.Add("p.Discontinued = 0");

        if (query.CategoryId.HasValue)
        {
            conditions.Add("p.CategoryId = @CategoryId");
            parameters.Add("CategoryId", query.CategoryId.Value);
        }

        if (!string.IsNullOrWhiteSpace(query.Keyword))
        {
            conditions.Add("p.ProductName LIKE @Keyword");
            parameters.Add("Keyword", $"%{query.Keyword.Trim()}%");
        }

        var whereSql = conditions.Count > 0 ? "WHERE " + string.Join(" AND ", conditions) : "";

        parameters.Add("Offset", (query.Page - 1) * query.PageSize);
        parameters.Add("PageSize", query.PageSize);

        // 一次送出兩個查詢：總筆數 + 這一頁的資料，只需要一次往返資料庫
        var sql = $"""
            SELECT COUNT(*) FROM Products p {whereSql};

            {SelectProductSql}
            {whereSql}
            ORDER BY p.ProductId
            OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;
            """;

        await using var connection = CreateConnection();
        using var multi = await connection.QueryMultipleAsync(sql, parameters);

        var totalCount = await multi.ReadSingleAsync<int>();
        var items = (await multi.ReadAsync<ProductDto>()).ToList();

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
        var sql = $"{SelectProductSql} WHERE p.ProductId = @Id;";

        await using var connection = CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<ProductDto>(sql, new { Id = id });
    }

    public async Task<bool> CategoryExistsAsync(int categoryId)
    {
        const string sql = """
            SELECT CASE WHEN EXISTS (SELECT 1 FROM Categories WHERE CategoryId = @CategoryId)
                        THEN 1 ELSE 0 END;
            """;

        await using var connection = CreateConnection();
        return await connection.ExecuteScalarAsync<bool>(sql, new { CategoryId = categoryId });
    }

    public async Task<int> AddAsync(Product product)
    {
        // OUTPUT INSERTED.ProductId：新增後直接回傳資料庫產生的 Id
        const string sql = """
            INSERT INTO Products (ProductName, CategoryId, QuantityPerUnit, UnitPrice, UnitsInStock, Discontinued)
            OUTPUT INSERTED.ProductId
            VALUES (@ProductName, @CategoryId, @QuantityPerUnit, @UnitPrice, @UnitsInStock, @Discontinued);
            """;

        await using var connection = CreateConnection();
        return await connection.ExecuteScalarAsync<int>(sql, product);
    }

    public async Task<bool> UpdateAsync(Product product)
    {
        const string sql = """
            UPDATE Products
            SET ProductName = @ProductName,
                CategoryId = @CategoryId,
                QuantityPerUnit = @QuantityPerUnit,
                UnitPrice = @UnitPrice,
                UnitsInStock = @UnitsInStock,
                Discontinued = @Discontinued
            WHERE ProductId = @ProductId;
            """;

        await using var connection = CreateConnection();
        var affectedRows = await connection.ExecuteAsync(sql, product);
        return affectedRows > 0;   // 影響 0 筆代表找不到這個商品
    }

    public async Task<bool> DiscontinueAsync(int id)
    {
        // 軟刪除：只把 Discontinued 設為 1，不真的刪除資料
        const string sql = "UPDATE Products SET Discontinued = 1 WHERE ProductId = @Id;";

        await using var connection = CreateConnection();
        var affectedRows = await connection.ExecuteAsync(sql, new { Id = id });
        return affectedRows > 0;
    }

    public async Task<IReadOnlyList<CategoryDto>> GetCategoriesAsync()
    {
        const string sql = """
            SELECT CategoryId, CategoryName, Description
            FROM Categories
            ORDER BY CategoryId;
            """;

        await using var connection = CreateConnection();
        return (await connection.QueryAsync<CategoryDto>(sql)).ToList();
    }
}