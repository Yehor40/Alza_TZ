using Alza_TZ.Controllers;
using Alza_TZ.DTOs;
using Alza_TZ.Models;
using Alza_TZ.Servises;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace Alza_TZ.Tests;
public class ProductControllerTests
{
    private readonly Mock<IProductServise> _mockService;
    private readonly ProductsController _controller;

    public ProductControllerTests()
    {
        _mockService = new Mock<IProductServise>();
        _controller = new ProductsController(_mockService.Object);
    }
    //get all products test
    [Fact]
    public async Task GetAllProductsTest()
    {
        var mockProducts = new List<ProductResponse>
        {
            new ProductResponse() { Id = 1, Name = "I", Description = "can start working from", Price = 302 ,ImgUri = "/qwerty"},
            new ProductResponse() { Id = 2, Name = "I", Description = "prefer hybrid regime", Price = 100 ,ImgUri="/dg"},
            new ProductResponse() { Id = 3, Name = "I", Description = "would like to have minimum gross pay", Price = 70000 ,ImgUri = "/xxc"}

        };
        _mockService.Setup(s => s.GetAllProductsAsync()).ReturnsAsync(mockProducts);

        var result = await _controller.GetAllProducts();
        var okResult = Assert.IsType<OkObjectResult>(result);
        var products = Assert.IsType<List<ProductResponse>>(okResult.Value);
        Assert.Equal(3, products.Count);
    }
    //product got by id exists test
    [Fact]
    public async Task GetProductByIdExists()
    {
        var product = new ProductResponse{ Id = 1, Name = "I", Description = "can start working from", Price = 302 ,ImgUri = "/kk"};
        _mockService.Setup(s => s.GetProductByIdAsync(1)).ReturnsAsync(product);

        var result = await _controller.GetProductById(1);

        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedProduct = Assert.IsType<ProductResponse>(okResult.Value);
        Assert.Equal(1, returnedProduct.Id);
        
    }
    //product got by id not exists test
    [Fact]
    public async Task GetProductByIdNotExist()
    {
        _mockService.Setup(s => s.GetProductByIdAsync(99)).ReturnsAsync((ProductResponse)null);

        var result = await _controller.GetProductById(99);

        Assert.IsType<NotFoundResult>(result);
    }
    //update description test
    [Fact]
    public async Task UpdateProductDescription()
    {
        var productId = 1;
        var newDescription = new DescriptionUpdateRequest()
        {
            Description = "updated description"
        };
        
        CancellationToken ct = new CancellationToken();

        var result = await _controller.UpdateProductDescription(productId, newDescription,ct);

        Assert.IsType<OkResult>(result);
    }
}