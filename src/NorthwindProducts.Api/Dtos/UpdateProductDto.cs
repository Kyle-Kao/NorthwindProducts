namespace NorthwindProducts.Api.Dtos;

public class UpdateProductDto : CreateProductDto
{
    public bool Discontinued { get; set; }
}