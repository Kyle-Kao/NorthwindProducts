using Microsoft.AspNetCore.Mvc;
using NorthwindProducts.Api.Dtos;
using NorthwindProducts.Api.Services;

namespace NorthwindProducts.Api.Controllers;

[ApiController]
[Route("api/categories")]
public class CategoriesController : ControllerBase
{
    private readonly IProductService _service;

    public CategoriesController(IProductService service)
    {
        _service = service;
    }

    // GET api/categories
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CategoryDto>>> GetCategories()
    {
        return Ok(await _service.GetCategoriesAsync());
    }
}