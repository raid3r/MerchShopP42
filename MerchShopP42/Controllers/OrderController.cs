using Microsoft.AspNetCore.Mvc;
using MerchShopP42.Models;
using MerchShopP42.Models.DTO;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using MerchShopP42.Models.Validation;
using MerchShopP42.Services;

namespace MerchShopP42.Controllers;

[ApiController]
[Route("api/orders")]
public class OrderController(
       IOrderService orderService
    /*
       MerchShopDb dbContext,
    IMapper mapper,
    ChangeOrderItemDtoValidator addOrderItemDtoValidator
    */
    ) : ControllerBase
{

    ///// <summary>
    ///// POST /api/orders — створює порожній кошик, повертає 201 і його id
    ///// </summary>
    ///// <returns></returns>
    //[HttpPost]
    //public async Task<IActionResult> CreateOrder()
    //{
    //    var order = new Order() { 
    //        Status = OrderStatus.Cart,
    //        CreatedAt = DateTime.UtcNow,
    //        PlacedAt = null
    //    };
    //    dbContext.Orders.Add(order);
    //    await dbContext.SaveChangesAsync();
    //    return CreatedAtAction(nameof(GetOrder), new { id = order.Id }, new { id = order.Id });
    //}


    //private async Task<Order?> GetOrderByIdAsync(int id)
    //{
    //    return await dbContext.Orders
    //        .Include(o => o.Items)
    //        .ThenInclude(i => i.Product)
    //        .FirstOrDefaultAsync(o => o.Id == id);
    //}

    ///// <summary>
    ///// GET /api/orders/{id} — перегляд кошика (OrderDto): позиції з назвою, кількістю, ціною 
    ///// та сумою рядка + загальна сума
    ///// </summary>
    ///// <param name="id">ІД замовлення</param>
    ///// <returns>Замовлення</returns>
    //[HttpGet("{id:int}")]
    //public async Task<IActionResult> GetOrder(int id)
    //{
    //    //var user = await GetCurrentUserAsync();
    //    //if (user.Role == UserRole.Admin)
    //    //{
    //    //    // обробка запиту для адміністратора
    //    //}
    //    //else if (user.Role == UserRole.Manager)
    //    //{
    //    //    // обробка запиту для менеджера
    //    //}
    //    //else if (user.Role == UserRole.User)
    //    //{
    //    //    // обробка запиту для звичайного користувача
    //    //}
    //    //else
    //    //{
    //    //    return Forbid(); // 403 Forbidden
    //    //}

    //    var order = await GetOrderByIdAsync(id);

    //    if (order == null)
    //    {
    //        return NotFound();
    //    }

    //    var orderDto = mapper.Map<OrderDto>(order);
    //    return Ok(orderDto);
    //}

    ///// <summary>
    ///// POST /api/orders/{id}/items — додає позицію до кошика. Якщо товар уже є в кошику, збільшує кількість
    ///// </summary>
    ///// <param name="id">ІД замовлення</param>
    ///// <param name="addOrderItemDto">Дані для додавання позиції</param>
    ///// <returns></returns>
    //[HttpPost("{id:int}/items")]
    //public async Task<IActionResult> ChangeOrderItem([FromRoute]int id, [FromBody] ChangeOrderItemDto changeOrderItemDto)
    //{
    //    // Validate the incoming DTO
    //    var validationResult = await addOrderItemDtoValidator.ValidateAsync(changeOrderItemDto);
    //    if (!validationResult.IsValid)
    //    {
    //        return BadRequest(validationResult.Errors); // 400 Bad Request with validation errors
    //    }

    //    // Знаходимо замовлення
    //    var order = await GetOrderByIdAsync(id);
    //    if (order == null)
    //    {
    //        validationResult.Errors.Add(new FluentValidation.Results.ValidationFailure("OrderId", "OrderId must exist."));
    //        return BadRequest(validationResult.Errors); // 400 Bad Request
    //    }

    //    if (order.Status == OrderStatus.Placed)
    //    {
    //        validationResult.Errors.Add(new FluentValidation.Results.ValidationFailure("OrderStatus", "Cannot modify items in a placed order."));
    //        return Conflict(validationResult.Errors); // 409 Conflict
    //    }

    //    // Перевіряємо, чи існує продукт і чи він доступний
    //    var product = await dbContext.Products.FindAsync(changeOrderItemDto.ProductId);
    //    if (product == null || !product.IsAvailable)
    //    {
    //        validationResult.Errors.Add(new FluentValidation.Results.ValidationFailure("ProductId", "ProductId must exist and be available."));

    //        return BadRequest(validationResult.Errors); // 400 Bad Request
    //    }

    //    //                               Більше 0                    Меньше 0
    //    // товар вже існує в кошику      додаємо кількість        зменшуємо кількість (якщо кількість стає <= 0, видаляємо позицію з кошика)
    //    // товара ще немає в кошику      створюємо нову позицію     +повертаємо 400 Bad Request (не можна зменшити кількість товару, якого немає в кошику)

    //    var existingItem = order.Items.FirstOrDefault(i => i.ProductId == changeOrderItemDto.ProductId);

    //    // Якщо товару немає в кошику і користувач намагається зменшити кількість, повертаємо 400 Bad Request
    //    if (existingItem == null && changeOrderItemDto.Quantity < 0)
    //    {
    //        validationResult.Errors.Add(new FluentValidation.Results.ValidationFailure("Quantity", "Cannot decrease quantity for a product that is not in the cart."));
    //        return BadRequest(validationResult.Errors); // 400 Bad Request
    //    }

    //    // Тестування
    //    // Якщо товару немає в кошику і користувач




    //    if (existingItem == null)
    //    {
    //        existingItem = new OrderItem
    //        {
    //            ProductId = changeOrderItemDto.ProductId,
    //            Quantity = 0,
    //            UnitPrice = product.Price
    //        };
    //        order.Items.Add(existingItem);
    //    }

    //    existingItem.Quantity += changeOrderItemDto.Quantity;

    //    if (existingItem.Quantity <= 0)
    //    {
    //        // Якщо кількість стає <= 0, видаляємо позицію з кошика
    //        order.Items.Remove(existingItem);
    //    }

    //    await dbContext.SaveChangesAsync();
    //    return NoContent(); // 204 No Content
    //}

    ///// <summary>
    ///// DELETE /api/orders/{id}/items/{productId} — прибрати позицію з кошика
    ///// </summary>
    ///// <param name="id">ІД замовлення</param>
    ///// <param name="productId">ІД продукта який треба видалити з корзини</param>
    ///// <returns></returns>
    //[HttpDelete("{id:int}/items/{productId:int}")]
    //public async Task<IActionResult> RemoveOrderItem([FromRoute] int id, [FromRoute] int productId)
    //{
    //    // Знаходимо замовлення
    //    var order = await GetOrderByIdAsync(id);
    //    if (order == null)
    //    {
    //        // Замовлення не знайдено, повертаємо 404 Not Found
    //        return NotFound(); // 404 Not Found
    //    }
    //    if (order.Status == OrderStatus.Placed)
    //    {
    //        return Conflict(new { message = "Cannot modify items in a placed order." }); // 409 Conflict
    //    }
    //    var itemToRemove = order.Items.FirstOrDefault(i => i.ProductId == productId);
    //    if (itemToRemove == null)
    //    {
    //        // Позиція не знайдена в замовленні, повертаємо 404 Not Found
    //        return NotFound(); // 404 Not Found
    //    }
    //    // Видаляємо позицію з замовлення
    //    order.Items.Remove(itemToRemove);
    //    // Зберігаємо зміни в базі даних
    //    await dbContext.SaveChangesAsync();
    //    // Повертаємо 204 No Content, оскільки видалення пройшло успішно
    //    return NoContent(); // 204 No Content
    //}


    //[HttpPost("{id:int}/clear")]
    //public async Task<IActionResult> ClearOrderItems([FromRoute] int id)
    //{
    //    // Знаходимо замовлення
    //    var order = await GetOrderByIdAsync(id);
    //    if (order == null)
    //    {
    //        return NotFound(); // 404 Not Found
    //    }
    //    if (order.Status == OrderStatus.Placed)
    //    {
    //        return Conflict(new { message = "Cannot modify items in a placed order." }); // 409 Conflict
    //    }
    //    // Очищаємо всі позиції в замовленні
    //    order.Items.Clear();
    //    await dbContext.SaveChangesAsync();
    //    return NoContent(); // 204 No Content
    //}

    /*
 Частина 2.1
POST /api/orders/{id}/clear — очистити всі позиції, але не видаляти сам кошик. Порожній кошик не можна оформити
POST /api/orders/{id}/items - дозволимо приймати від'ємну кількість (quantity < 0) для зменшення кількості. Якщо кількість стає <= 0, видаляємо позицію з кошика.

    POST /api/orders/{id}/checkout — статус стає Placed, записується PlacedAt
Порожній кошик оформити не можна: 400
Після оформлення будь-яке додавання чи видалення повертає 409 Conflict із зрозумілим повідомленням

 */
    [HttpPost("{id:int}/checkout")]
    public async Task<IActionResult> CheckoutOrder([FromRoute] int id)
    {
        try
        {
            await orderService.CheckoutAsync(id);
            return NoContent(); // 204 No Content

        }
        catch (KeyNotFoundException)
        {
            return NotFound(); // 404 Not Found
        }
        catch (InvalidOperationException ex)
        {
            if (ex.Message.Contains("already been placed"))
            {
                return Conflict(new { message = ex.Message }); // 409 Conflict
            }
            else if (ex.Message.Contains("empty cart"))
            {
                return BadRequest(new { message = ex.Message }); // 400 Bad Request
            }
            else
            {
                return StatusCode(500, new { message = "An unexpected error occurred." }); // 500 Internal Server Error
            }
        }
        catch (Exception)
        {
            return StatusCode(500, new { message = "An unexpected error occurred." }); // 500 Internal Server Error
        }
    }

}

/*
 
 Створити тести для меотдів контролера OrderController:
  
 public async Task<IActionResult> CheckoutOrder([FromRoute] int id)
 public async Task<IActionResult> CreateOrder()
 public async Task<IActionResult> GetOrder(int id)

можна створбювати сервіси, репозиторії, інтерфейси

    


public async Task<IActionResult> ChangeOrderItem([FromRoute]int id, [FromBody] ChangeOrderItemDto changeOrderItemDto)
    public async Task<IActionResult> RemoveOrderItem([FromRoute] int id, [FromRoute] int productId)
    public async Task<IActionResult> ClearOrderItems([FromRoute] int id)
    
  
 */ 