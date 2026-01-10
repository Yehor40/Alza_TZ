using Alza_TZ.Controllers.v2;
using Alza_TZ.DTOs;
using Alza_TZ.Servises;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace Alza_TZ.Tests.Unit.v2;

public class ProductControllerTests
{
    private readonly Mock<IProductServise> _mockService;
    private readonly ProductsController _controller;

    public ProductControllerTests()
    {
        _mockService = new Mock<IProductServise>();
        _controller = new ProductsController(_mockService.Object);
    }
    //get all products paginated test
    [Fact]
    public async Task GetAllProductsPaginatedTest()
    {
        int page =1;
        int pageSize = 3;
        var mockProducts = new List<ProductResponse>
        {
            new ProductResponse { Id = 1, Name = "I", Description = "can start working from", Price = 302,ImgUri = "/ddd"},
            new ProductResponse { Id = 2, Name = "I", Description = "prefer hybrid regime", Price = 100 ,ImgUri = "/cc"},
            new ProductResponse { Id = 3, Name = "I", Description = "would like to have minimum gross pay", Price = 65000 ,ImgUri = "/ds"}

        };
        var expectedResult = new PagedResult<ProductResponse>
        {
            Items = mockProducts,
            TotalItems = 3, // Total count in memmory
            PageNumber = page,
            PageSize = pageSize
        };
        var totalItems = mockProducts.Count;
        
        _mockService.Setup(s => s.GetAllProductsPaginatedAsync(page, pageSize))
            .ReturnsAsync(expectedResult);
        
        var result = await _controller.GetAllProductsPaginated(page, pageSize);

        var okResult = Assert.IsType<OkObjectResult>(result);
        
        var value = Assert.IsType<PagedResult<ProductResponse>>(okResult.Value);
        
        Assert.Equal(pageSize,value.Items.Count());  
        Assert.Equal(totalItems, value.TotalItems); 
    }
}