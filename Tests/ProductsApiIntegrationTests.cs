using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;

namespace AdminPanel.Tests;

public class ProductsApiIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public ProductsApiIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetProducts_WithoutToken_ReturnsUnauthorized()
    {
        var response = await _client.GetAsync("/api/Products");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Login_WithWrongCredentials_ReturnsUnauthorized()
    {
        var content = new StringContent(
            "{\"username\":\"wrong\",\"password\":\"wrong\"}",
            System.Text.Encoding.UTF8, "application/json");

        var response = await _client.PostAsync("/api/Auth/login", content);
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}