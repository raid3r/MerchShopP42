using Microsoft.AspNetCore.Mvc;
using MerchShopP42.Models;
using MerchShopP42.Models.DTO;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using MerchShopP42.Models.Validation;
using MerchShopP42.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;

namespace MerchShopP42.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = Roles.Manager)]
public class ManagerOrderController(
       IManagerOrderService orderService,
       IMapper mapper
    /*
       MerchShopDb dbContext,
    
    ChangeOrderItemDtoValidator addOrderItemDtoValidator
    */
    ) : ControllerBase
{

    /// <summary>
    /// GET /api/orders/{id} — перегляд кошика (OrderDto): позиції з назвою, кількістю, ціною 
    /// та сумою рядка + загальна сума
    /// </summary>
    /// <param name="id">ІД замовлення</param>
    /// <returns>Замовлення</returns>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetOrder(int id)
    {
        var order = await orderService.GetOrderByIdAsync(id);

        if (order == null)
        {
            return NotFound();
        }

        var orderDto = mapper.Map<OrderDto>(order);
        return Ok(orderDto);

    }
}