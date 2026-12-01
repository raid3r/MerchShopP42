using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Mvc.Testing;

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
}
