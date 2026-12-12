using Microsoft.AspNetCore.Mvc;
using MerchShopP42.Models.ForTest;
using Moq;
using AutoMapper;
using MerchShopP42.Controllers;
using MerchShopP42.Models.DTO;
using MerchShopP42.Models.Validation;
using MerchShopP42.Models;
using MerchShopP42.Services;

namespace MerchShopP42.Services.Tests;


public class OrderServiceTest
{
    //[Fact]
    //public async Task GetOrderByIdAsync_ReturnsOrderIfFound()
    //{
    //    var repository = new Mock<IOrderRepository>();
    //    repository
    //        .Setup(r => r.GetOrderByIdAsync(1))
    //        .ReturnsAsync(new Order { Id = 1, Status = OrderStatus.Cart });

    //    var service = new OrderService(repository.Object);

    //    var order = await service.GetOrderByIdAsync(1);

    //    Assert.NotNull(order);
    //    Assert.Equal(1, order.Id);
    //    Assert.Equal(OrderStatus.Cart, order.Status);
    //    repository.Verify(r => r.GetOrderByIdAsync(1), Times.Once);
    //}

    //[Fact(DisplayName = "GetOrderByIdAsync Returns Null If Not Found")]
    //public async Task GetOrderByIdAsync_ReturnsNullIfNotFound()
    //{
    //    var repository = new Mock<IOrderRepository>();
    //    repository
    //        .Setup(r => r.GetOrderByIdAsync(999))
    //        .ReturnsAsync((Order?)null);

    //    var service = new OrderService(repository.Object);
    //    var order = await service.GetOrderByIdAsync(999);

    //    Assert.Null(order);
    //    repository.Verify(r => r.GetOrderByIdAsync(999), Times.Once);
    //}


    //public async Task<Order?> GetOrderByIdAsync(int orderId)
    //{
    //    return await orderRepository.GetOrderByIdAsync(orderId);
    //}


    //[Fact]
    //public async Task CheckoutOrder_Returns409Conflict()
    //{
    //    var orderId = 1; // Припустимо, що це ID замовлення, яке вже оформлено
    //    var orderService = new Mock<IOrderService>();
    //    orderService
    //        .Setup(s => s.CheckoutAsync(orderId)) // мок методу CheckoutAsync
    //        .ThrowsAsync(new InvalidOperationException("Order has already been placed."));
    //    // викидає виключення, яке ми очікуємо для 409 Conflict

    //    var controller = new OrderController(       
    //        orderService: orderService.Object
    //        );


    //    var result = await controller.CheckoutOrder(orderId);
    //    Assert.IsType<ConflictObjectResult>(result); // Перевіряємо, що результат є 409 Conflict
    //}


    //[Fact]
    //public async Task CheckoutOrder_Returns400BadRequest()
    //{
    //    var orderId = 2; // Припустимо, що це ID порожнього кошика
        
    //    var orderService = new Mock<IOrderService>();
    //    orderService
    //        .Setup(s => s.CheckoutAsync(orderId)) // мок методу CheckoutAsync
    //        .ThrowsAsync(new InvalidOperationException("Cannot checkout an empty cart."));

    //    var controller = new OrderController(
    //        orderService: orderService.Object
    //        );

    //    var result = await controller.CheckoutOrder(orderId);
    //    Assert.IsType<BadRequestObjectResult>(result); // Перевіряємо, що результат є 400 Bad Request
    //}


    //[Fact]
    //public async Task CheckoutOrder_Returns404NotFound()
    //{
    //    var orderId = 999; // Припустимо, що такого замовлення не існує
        
    //    var orderService = new Mock<IOrderService>();
    //    orderService
    //        .Setup(s => s.CheckoutAsync(orderId)) // мок методу CheckoutAsync
    //        .ThrowsAsync(new KeyNotFoundException($"Order with ID {orderId} not found."));

    //    var controller = new OrderController(
    //        orderService: orderService.Object
    //        );

    //    var result = await controller.CheckoutOrder(orderId);
    //    Assert.IsType<NotFoundResult>(result); // Перевіряємо, що результат є 404 Not Found
    //}

    //[Fact]
    //public async Task CheckoutOrder_Returns204NoContent()
    //{
    //    var orderId = 3; // Припустимо, що це ID кошика з позиціями

    //    var orderService = new Mock<IOrderService>();
    //    orderService
    //        .Setup(s => s.CheckoutAsync(orderId)) // мок методу CheckoutAsync
    //        .Returns(Task.CompletedTask); // Повертаємо завершене завдання без виключень


    //    var controller = new OrderController(
    //        orderService: orderService.Object
    //        );

    //    var result = await controller.CheckoutOrder(orderId);
    //    Assert.IsType<NoContentResult>(result); // Перевіряємо, що результат є 204 No Content

    //    //    var orderId = 3; // Припустимо, що це ID кошика з позиціями
    //    //    var repository = new Mock<TestOrderRepository>(new List<Order>
    //    //    {
    //    //        new Order
    //    //        {
    //    //            Id = orderId,
    //    //            Status = OrderStatus.Cart, // Кошик з позиціями
    //    //            CreatedAt = DateTime.UtcNow,
    //    //            PlacedAt = null,
    //    //            Items = new List<OrderItem>
    //    //            {
    //    //                new OrderItem { Id = 1, ProductId = 1, Quantity = 2, UnitPrice = 10.0m }
    //    //            }
    //    //        }
    //    //    })
    //    //    { CallBase = true }.Object;
    //    //    var controller = new OrderController(
    //    //        orderRepository: repository
    //    //        );
    //    //    var result = await controller.CheckoutOrder(orderId);
    //    //    Assert.IsType<NoContentResult>(result);

    //    //    // Перевіряємо, що статус замовлення змінився на Placed, PlacedAt встановлено та метод UpdateAsync був викликаний
    //    //    var updatedOrder = await repository.GetOrderByIdAsync(orderId);
    //    //    // Перевіряємо, що статус замовлення змінився на Placed
    //    //    Assert.Equal(OrderStatus.Placed, updatedOrder.Status);
    //    //    // Перевіряємо, що PlacedAt не є null
    //    //    Assert.NotNull(updatedOrder.PlacedAt);

    //    //    var mockRepository = Mock.Get(repository);
    //    //    // Перевіряємо, що метод UpdateAsync був викликаний один раз з правильним замовленням
    //    //    mockRepository.Verify(r => r.UpdateAsync(It.Is<Order>(o => o.Id == orderId && o.Status == OrderStatus.Placed)), Times.Once);
    //}
}
