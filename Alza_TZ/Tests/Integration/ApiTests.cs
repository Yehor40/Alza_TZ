using Alza_TZ.Application.Common.DTOs;
using Alza_TZ.Domain.Entities;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace Alza_TZ.Tests.Integration;

public class ApiTests : IClassFixture<IntegrationTestFactory<Program>>
{
    private readonly HttpClient _client;

    public ApiTests(IntegrationTestFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetAllProducts_ReturnsSuccessAndList()
    {
        var response = await _client.GetAsync("/api/v1/Products");
        response.EnsureSuccessStatusCode();
        var products = await response.Content.ReadFromJsonAsync<List<ProductResponse>>();
        Assert.NotNull(products);
        Assert.NotEmpty(products);
    }

    [Fact]
    public async Task GetProductById_ReturnsSuccess_WhenExists()
    {
        var response = await _client.GetAsync("/api/v1/Products/1");
        response.EnsureSuccessStatusCode();
        var product = await response.Content.ReadFromJsonAsync<ProductResponse>();
        Assert.Equal(1, product!.Id);
    }

    [Fact]
    public async Task GetProductById_ReturnsNotFound_WhenNotExists()
    {
        var response = await _client.GetAsync("/api/v1/Products/999");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task UpdateDescription_ReturnsNoContent_WhenValid()
    {
        var request = new DescriptionUpdateRequest { Description = "Updated via Integration Test" };
        var response = await _client.PatchAsync("/api/v1/Products/1/description", JsonContent.Create(request));
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        // Verify update
        var getResponse = await _client.GetAsync("/api/v1/Products/1");
        var product = await getResponse.Content.ReadFromJsonAsync<ProductResponse>();
        Assert.Equal("Updated via Integration Test", product!.Description);
    }

    [Fact]
    public async Task UpdateDescription_ReturnsBadRequest_WhenInvalid()
    {
        var request = new DescriptionUpdateRequest { Description = "" }; // Invalid empty
        var response = await _client.PatchAsync("/api/v1/Products/1/description", JsonContent.Create(request));
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetPaginatedProducts_ReturnsSuccessAndPagedResult()
    {
        var response = await _client.GetAsync("/api/v2/Products/paginated?pageNumber=1&pageSize=2");
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<PagedResult<ProductResponse>>();
        Assert.NotNull(result);
        Assert.Equal(2, result.Items.Count);
        Assert.Equal(1, result.PageNumber);
    }
}
