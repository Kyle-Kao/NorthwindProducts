using System.ComponentModel.DataAnnotations;

namespace NorthwindProducts.Api.Dtos;

public class CreateProductDto
{
    [Required(ErrorMessage = "商品名稱為必填")]
    [StringLength(40, ErrorMessage = "商品名稱最多 40 個字")]
    public string ProductName { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "請選擇商品分類")]
    public int CategoryId { get; set; }

    [StringLength(20, ErrorMessage = "包裝規格最多 20 個字")]
    public string? QuantityPerUnit { get; set; }

    [Range(typeof(decimal), "0.01", "1000000", ErrorMessage = "價格必須介於 0.01 到 1,000,000 之間")]
    public decimal UnitPrice { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "庫存不能是負數")]
    public int UnitsInStock { get; set; }
}