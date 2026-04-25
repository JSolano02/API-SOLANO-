using Microsoft.AspNetCore.Mvc;
using MiPrimerAPI.DTOs;
using MiPrimerAPI.Services;

namespace MiPrimerAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductController : ControllerBase
{
    private readonly ProductService _service;

    public ProductController(ProductService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var products = await _service.GetAllProductsAsync();
        return Ok(products);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var product = await _service.GetProductByIdAsync(id);

        if (product == null)
        {
            return NotFound(new { message = "Producto no encontrado." });
        }

        return Ok(product);
    }

    [HttpPost]
    public async Task<IActionResult> Create(ProductCreateDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
        {
            return BadRequest(new { message = "El nombre es obligatorio." });
        }

        if (dto.Price <= 0)
        {
            return BadRequest(new { message = "El precio debe ser mayor que 0." });
        }

        var product = await _service.CreateProductAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, ProductUpdateDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
        {
            return BadRequest(new { message = "El nombre es obligatorio." });
        }

        if (dto.Price <= 0)
        {
            return BadRequest(new { message = "El precio debe ser mayor que 0." });
        }

        var product = await _service.UpdateProductAsync(id, dto);

        if (product == null)
        {
            return NotFound(new { message = "Producto no encontrado." });
        }

        return Ok(product);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteProductAsync(id);

        if (!deleted)
        {
            return NotFound(new { message = "Producto no encontrado." });
        }

        return Ok(new { message = "Producto eliminado correctamente." });
    }
}
