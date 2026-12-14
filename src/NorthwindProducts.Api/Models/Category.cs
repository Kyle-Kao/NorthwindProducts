namespace NorthwindProducts.Api.Models;

public class Category
{
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string? Description { get; set; }

    // 一個分類有很多商品（一對多）
    public ICollection<Product> Products { get; set; } = new List<Product>();
}