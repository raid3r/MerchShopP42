using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using MerchShopP42.Models;
using System.Net.Http.Json;
using MerchShopP42.Models.DTO;

namespace MerchShopP42.Tests.Integration;

public class CheckoutSmokeTests(TestWebApplicationFactory factory) : IClassFixture<TestWebApplicationFactory>
{

    [Fact]
    public async Task OrderCheckout_NonExistingOrder_ReturnsNotFound()
    {
        // Arrange
        var client = factory.CreateClient();
        var nonExistingOrderId = 9999;
        // Act
        var response = await client.PostAsync($"/api/orders/{nonExistingOrderId}/checkout", null);
        // Assert
        Assert.Equal(System.Net.HttpStatusCode.NotFound, response.StatusCode);
    }

    // Створення нового замовлення
    [Fact]
    public async Task CreateOrder_ReturnsCreated()
    {
        // Arrange
        var client = factory.CreateClient();

        // Використовуємо scope для отримання dbContext тому що він створюється як scoped service, а не singleton
        using var scope = factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<MerchShopDb>();


        // Act
        var request = new HttpRequestMessage(HttpMethod.Post, "/api/orders");
        request.Headers.Add("Accept", "application/json");
        request.Headers.Add("Authorization", "Bearer test-token"); // Якщо потрібна авторизація, додайте токен

        var response = await client.SendAsync(request);
        // Assert
        Assert.Equal(System.Net.HttpStatusCode.Created, response.StatusCode);

        // Перевірка, що замовлення було додано до бази даних
        // Отримуємо OrderDto з відповіді
        var orderDto = await response.Content.ReadFromJsonAsync<OrderDto>();
        
        // Пеервіряємо що в базі даних існує замовлення з таким Id
        var createdOrder = await dbContext.Orders.FindAsync(orderDto!.Id);
        Assert.NotNull(createdOrder);

    }

    // отримання по id замовлення - не існує - 404


    // отримання по id замовлення - існує - 200 + відповідь з OrderDto
    [Fact]
    public async Task GetOrder_ExistingOrder_ReturnsOkWithOrderDto()
    {
        // Arrange
        var client = factory.CreateClient();
        // Використовуємо scope для отримання dbContext тому що він створюється як scoped service, а не singleton
        using var scope = factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<MerchShopDb>();
        // Створюємо замовлення в базі даних для тесту
        var order = new Order
        {
            Status = OrderStatus.Cart,
            CreatedAt = DateTime.UtcNow,
            PlacedAt = null
        };
        dbContext.Orders.Add(order);
        await dbContext.SaveChangesAsync();

        // у замовлення з'явиться Id після збереження, тому ми можемо використовувати його для запиту

        // Act
        var response = await client.GetAsync($"/api/orders/{order.Id}");
        // Assert
        Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
        var orderDto = await response.Content.ReadFromJsonAsync<OrderDto>();
        Assert.NotNull(orderDto);
        Assert.Equal(order.Id, orderDto!.Id);
    }


    // Asp.net -> controller -> service -> repository -> dbcontext
    // відповідь   <-

    /*
     Перевести тестову базу даних на використання бази даних у пам`яті
    Реализувати декілько інтеграційних тестів методів контролера який працює з замовленнями
    додаючи свої записи в базу даних і перевіряючи що ваш код повертає саме те 
    що в базі даних записано, і зміни які він вносить потрапляють в базу даних
     * 
     */

}
