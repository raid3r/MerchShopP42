using Microsoft.AspNetCore.Mvc;

namespace MerchShopP42.Controllers;

[ApiController]
[Route("api/test")]
public class TestController : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> ForAll()
    {
        // Виконуємо деякі асинхронні операції
        await Task.Delay(100); // Імітація асинхронної роботи
        return Ok(new { message = "Content For all" });
    }


    [HttpGet("admin")]
    public async Task<IActionResult> ForAdmin()
    {
        // Виконуємо деякі асинхронні операції
        await Task.Delay(100); // Імітація асинхронної роботи
        return Ok(new { message = "Content For Admin" });
    }

}
