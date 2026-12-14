namespace NorthwindProducts.Api.Models;

public class Product
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;

    // 外來鍵：放在「多」的那一邊
    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    public string? QuantityPerUnit { get; set; }
    public decimal UnitPrice { get; set; }
    public int UnitsInStock { get; set; }

    // 下架（軟刪除）用的欄位
    public bool Discontinued { get; set; }
}