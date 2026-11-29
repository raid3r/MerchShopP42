using Microsoft.AspNetCore.Mvc;
using MerchShopP42.Models;
using MerchShopP42.Models.DTO;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
namespace MerchShopP42.Controllers;

[ApiController]
[Route("api/products")]
public class ProductController(MerchShopDb dbContext) : ControllerBase
{

    /*
     * GET /api/products — список ProductDto (Id, Name, Price), лише товари з IsAvailable = true
        GET /api/products/{id} — один товар або 404
     * 
     */
    [HttpGet]
    public async Task<ActionResult<List<ProductDto>>> GetProducts([FromServices] IMapper mapper)
    {
        var products = await dbContext.Products
            .Where(p => p.IsAvailable) // Фільтруємо лише доступні товари
            .ToListAsync();

        var productDtos = mapper.Map<List<ProductDto>>(products);
        return Ok(productDtos);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductDto>> GetProduct(int id, [FromServices] IMapper mapper)
    {
        var product = await dbContext.Products
            .Where(p => p.Id == id && p.IsAvailable) // Фільтруємо лише доступні товари
            .FirstOrDefaultAsync();


        if (product == null)
        {
            return NotFound();
        }
        var productDto = mapper.Map<ProductDto>(product);
        return Ok(productDto);
    }

}
