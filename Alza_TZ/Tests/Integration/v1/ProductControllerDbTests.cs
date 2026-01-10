using Alza_TZ.Controllers.v1;
using Alza_TZ.Data;
using Alza_TZ.DTOs;
using Alza_TZ.Mappings;
using Alza_TZ.Servises;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace Alza_TZ.Tests.Integration.v1;

public class ProductControllerDbTests: IDisposable
{
    private readonly IProductServise _servise;
    private readonly ProductsController _controller;
    private readonly ProductsContext _context;
    private readonly IMapper _mapper;
    
    public ProductControllerDbTests()
    {
        TestHelper.LoadDotEnv();
        
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection");
        
        var options = new DbContextOptionsBuilder<ProductsContext>()
            .UseSqlServer(connectionString)
            .Options;

        _context = new ProductsContext(options);
        
        _context.Database.EnsureCreated();
        
        var mappingConfig = new MapperConfiguration(mc =>
        {
            mc.AddProfile(new MappingProfile()); 
        });
        
        _mapper = mappingConfig.CreateMapper();
        _servise = new ProductServise(_context,_mapper,NullLogger<ProductServise>.Instance);
        _controller = new ProductsController(_servise);

    }
    //get all products paginated test
    [Fact]
    public async Task GetAllProductsTestRealDB()
    {
        var result = await _controller.GetAllProducts();
        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var products = Assert.IsType<List<ProductResponse>>(okResult.Value);
        Assert.Equal(10,products.Count());
    }
    // get product by id test
    [Fact]
    public async Task GetProductById()
    {
        var result = await _controller.GetProductById(1);

        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedProduct = Assert.IsType<ProductResponse>(okResult.Value);
        Assert.Equal(1, returnedProduct.Id);
    }
    //product got by id not exists test
    [Fact]
    public async Task GetProductByIdNotExist()
    {
        var result = await _controller.GetProductById(99);

        Assert.IsType<NotFoundResult>(result);
    }
    //update description test
    [Fact]
    public async Task UpdateProductDescription()
    {
        int id = 1;
        CancellationToken ct = new CancellationToken();
        var newDescription = new DescriptionUpdateRequest()
        {
            Description = "why do people leave your company?"
        };

        var result = await _controller.UpdateProductDescription( id,newDescription,ct);

        Assert.IsType<OkResult>(result); 
    }
    public void Dispose()
    {
        _context.Dispose();
    }
}