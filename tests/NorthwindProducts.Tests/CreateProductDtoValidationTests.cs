using System.ComponentModel.DataAnnotations;
using NorthwindProducts.Api.Dtos;

namespace NorthwindProducts.Tests;

public class CreateProductDtoValidationTests
{
    private static List<ValidationResult> Validate(object dto)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(dto, new ValidationContext(dto), results, validateAllProperties: true);
        return results;
    }

    [Fact]
    public void ValidDto_HasNoErrors()
    {
        var dto = new CreateProductDto { ProductName = "Chai", CategoryId = 1, UnitPrice = 18, UnitsInStock = 39 };

        Assert.Empty(Validate(dto));
    }

    [Fact]
    public void InvalidDto_ReportsEachInvalidField()
    {
        var dto = new CreateProductDto { ProductName = "", CategoryId = 0, UnitPrice = -1, UnitsInStock = -5 };

        var errors = Validate(dto).SelectMany(r => r.MemberNames).ToList();

        Assert.Contains(nameof(CreateProductDto.ProductName), errors);
        Assert.Contains(nameof(CreateProductDto.CategoryId), errors);
        Assert.Contains(nameof(CreateProductDto.UnitPrice), errors);
        Assert.Contains(nameof(CreateProductDto.UnitsInStock), errors);
    }
}