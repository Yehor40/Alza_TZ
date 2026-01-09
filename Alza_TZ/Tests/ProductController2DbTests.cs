using Alza_TZ.Controllers;
using Alza_TZ.Data;
using Alza_TZ.DTOs;
using Alza_TZ.Mappings;
using Alza_TZ.Models;
using Alza_TZ.Servises;
using AutoMapper;
using DotNetEnv;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Alza_TZ.Tests;

public class ProductController2DbTests : IDisposable
{
    private readonly IProductServise _servise;
    private readonly Products2Controller _controller;
    private readonly ProductsContext _context;
    private readonly IMapper _mapper;
    
    public ProductController2DbTests()
    {
        TestHelper.LoadDotEnv();
        
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection");
        
        var options = new DbContextOptionsBuilder<ProductsContext>()
            .UseSqlServer(connectionString)
            .Options;

        _context = new ProductsContext(options);
        
        var mappingConfig = new MapperConfiguration(mc =>
        {
            mc.AddProfile(new MappingProfile()); 
        });
        
        _mapper = mappingConfig.CreateMapper();
        _servise = new ProductServise(_context,_mapper,NullLogger<ProductServise>.Instance);
        _controller = new Products2Controller(_servise);
    }

    //get all products paginated test
    [Fact]
    public async Task  GetAllProductsPaginatedTestRealDB()
    {
        int page = 1;
        int pageSize = 10;
        var result = await _controller.GetAllProductsPaginated(page, pageSize);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedProducts = Assert.IsType<PagedResult<ProductResponse>>(okResult.Value);

        var products = returnedProducts.Items;

        Assert.Equal(pageSize, products.Count());
    }


    public void Dispose()
    {
        _context.Dispose();
    }
}