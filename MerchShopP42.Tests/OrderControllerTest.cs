using Microsoft.AspNetCore.Mvc;
using MerchShopP42.Models.ForTest;
using Moq;
using AutoMapper;
using MerchShopP42.Controllers;
using MerchShopP42.Models.DTO;
using MerchShopP42.Models.Validation;
using MerchShopP42.Models;
using MerchShopP42.Services;

namespace MerchShopP42.Tests;


public class TestOrderRepository : IOrderRepository
{
    private readonly List<Order> _orders;
    public TestOrderRepository(List<Order> orders)
    {
        _orders = orders;
    }
    public virtual Task<Order?> GetOrderByIdAsync(int orderId)
    {
        var order = _orders.FirstOrDefault(o => o.Id == orderId);
        return Task.FromResult(order);
    }

    public virtual Task UpdateAsync(Order order)
    {
        // У тестовому репозиторії ми просто оновлюємо об'єкт у списку
        var existingOrder = _orders.FirstOrDefault(o => o.Id == order.Id);
        if (existingOrder != null)
        {
            existingOrder.Status = order.Status;
            existingOrder.PlacedAt = order.PlacedAt;
            existingOrder.Items = order.Items;
        }
        return Task.CompletedTask;
    }
}

public class OrderControllerTest
{


    [Fact]
    public async Task CheckoutOrder_Returns409Conflict()
    {
        /*
         public class OrderController(
            MerchShopDb dbContext,
            IMapper mapper,
            ChangeOrderItemDtoValidator addOrderItemDtoValidator
    ) : ControllerBase
         */

        var orderId = 1; // Припустимо, що це ID замовлення, яке вже оформлено

        var repository = new TestOrderRepository(new List<Order>
        {
            new Order
            {
                Id = orderId,
                Status = OrderStatus.Placed, // Замовлення вже оформлено
                CreatedAt = DateTime.UtcNow,
                PlacedAt = DateTime.UtcNow,
                Items = new List<OrderItem>
                {
                    new OrderItem { Id = 1, ProductId = 1, Quantity = 2, UnitPrice = 10.0m }
                }
            }
        });


        var controller = new OrderController(
            orderRepository: repository
            );


        var result = await controller.CheckoutOrder(orderId);

        Assert.IsType<ConflictObjectResult>(result); // Перевіряємо, що результат є 409 Conflict
    }


    [Fact]
    public async Task CheckoutOrder_Returns400BadRequest()
    {
        var orderId = 2; // Припустимо, що це ID порожнього кошика
        var repository = new TestOrderRepository(new List<Order>
        {
            new Order
            {
                Id = orderId,
                Status = OrderStatus.Cart, // Порожній кошик
                CreatedAt = DateTime.UtcNow,
                PlacedAt = null,
                Items = new List<OrderItem>() // Порожній список позицій
            }
        });
        var controller = new OrderController(
            orderRepository: repository
            );
        var result = await controller.CheckoutOrder(orderId);
        Assert.IsType<BadRequestObjectResult>(result); // Перевіряємо, що результат є 400 Bad Request
    }


    [Fact]
    public async Task CheckoutOrder_Returns404NotFound()
    {
        var orderId = 999; // Припустимо, що такого замовлення не існує
        var repository = new TestOrderRepository(new List<Order>()); // Порожній список замовлень
        var controller = new OrderController(
            orderRepository: repository
            );
        var result = await controller.CheckoutOrder(orderId);
        Assert.IsType<NotFoundResult>(result); // Перевіряємо, що результат є 404 Not Found
    }

    [Fact]
    public async Task CheckoutOrder_Returns204NoContent()
    {
        var orderId = 3; // Припустимо, що це ID кошика з позиціями
        var repository = new Mock<TestOrderRepository>(new List<Order>
        {
            new Order
            {
                Id = orderId,
                Status = OrderStatus.Cart, // Кошик з позиціями
                CreatedAt = DateTime.UtcNow,
                PlacedAt = null,
                Items = new List<OrderItem>
                {
                    new OrderItem { Id = 1, ProductId = 1, Quantity = 2, UnitPrice = 10.0m }
                }
            }
        }) { CallBase = true }.Object;
        var controller = new OrderController(
            orderRepository: repository
            );
        var result = await controller.CheckoutOrder(orderId);
        Assert.IsType<NoContentResult>(result);

        // Перевіряємо, що статус замовлення змінився на Placed, PlacedAt встановлено та метод UpdateAsync був викликаний
        var updatedOrder = await repository.GetOrderByIdAsync(orderId);
        // Перевіряємо, що статус замовлення змінився на Placed
        Assert.Equal(OrderStatus.Placed, updatedOrder.Status);
        // Перевіряємо, що PlacedAt не є null
        Assert.NotNull(updatedOrder.PlacedAt);

        var mockRepository = Mock.Get(repository);
        // Перевіряємо, що метод UpdateAsync був викликаний один раз з правильним замовленням
        mockRepository.Verify(r => r.UpdateAsync(It.Is<Order>(o => o.Id == orderId && o.Status == OrderStatus.Placed)), Times.Once);
    }
}
