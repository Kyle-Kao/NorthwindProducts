using System.ComponentModel.DataAnnotations;

namespace NorthwindProducts.Api.Dtos;

public class ProductQuery
{
    [Range(1, int.MaxValue, ErrorMessage = "頁碼必須大於 0")]
    public int Page { get; set; } = 1;

    // 限制每頁筆數上限，避免一次查詢大量資料
    [Range(1, 100, ErrorMessage = "每頁筆數必須介於 1 到 100 之間")]
    public int PageSize { get; set; } = 10;

    public int? CategoryId { get; set; }

    public string? Keyword { get; set; }

    // 預設不顯示已下架的商品
    public bool IncludeDiscontinued { get; set; } = false;
}