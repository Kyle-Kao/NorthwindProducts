using Microsoft.AspNetCore.Mvc;
using NorthwindProducts.Api.Dtos;
using NorthwindProducts.Api.Services;

namespace NorthwindProducts.Api.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _service;

    public ProductsController(IProductService service)
    {
        _service = service;
    }

    // GET api/products?page=1&pageSize=10&categoryId=2&keyword=chef
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResult<ProductDto>>> GetProducts([FromQuery] ProductQuery query)
    {
        return Ok(await _service.GetProductsAsync(query));
    }

    // GET api/products/5
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductDto>> GetProduct(int id)
    {
        var product = await _service.GetProductAsync(id);
        return product is null ? NotFound() : Ok(product);
    }

    // POST api/products
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ProductDto>> CreateProduct(CreateProductDto dto)
    {
        var created = await _service.CreateProductAsync(dto);
        // 201 Created，並在 Location header 附上新商品的網址
        return CreatedAtAction(nameof(GetProduct), new { id = created.ProductId }, created);
    }

    // PUT api/products/5
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateProduct(int id, UpdateProductDto dto)
    {
        var updated = await _service.UpdateProductAsync(id, dto);
        return updated ? NoContent() : NotFound();
    }

    // DELETE api/products/5（軟刪除：下架）
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DiscontinueProduct(int id)
    {
        var discontinued = await _service.DiscontinueProductAsync(id);
        return discontinued ? NoContent() : NotFound();
    }
}