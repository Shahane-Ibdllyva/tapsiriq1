using Application.DTOs;
using Application.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateProduct([FromBody] ProductCreateDto dto)
    {
        int createdProductId = await _productService.CreateProductWithDetailsAsync(dto);

        return Ok(new
        {
            message = "Məhsul uğurla əlavə edildi.",
            productId = createdProductId
        });
    }

    [HttpPost("create-with-categories")]
    public async Task<IActionResult> CreateProductWithCategories([FromBody] ProductCreateDto dto)
    {
        if (dto == null)
        {
            return BadRequest("Məlumatlar boş ola bilməz.");
        }

        int productId = await _productService.CreateProductWithCategoriesAsync(dto);

        return Ok(new { Message = "Məhsul və kateqoriyalar uğurla əlavə edildi.", ProductId = productId });
    }

    [HttpPut("update-with-categories")]
    public async Task<IActionResult> UpdateProductCategories([FromBody] UpdateProductWithCategoryDto dto)
    {
        var result = await _productService.UpdateProductWithCategoriesAsync(dto);

        return Ok(new
        {
            Message = "Məhsulun kateqoriyaları uğurla yeniləndi",
            Data = result
        });
    }

}