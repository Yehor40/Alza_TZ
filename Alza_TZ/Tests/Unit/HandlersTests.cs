using Alza_TZ.Application.Features.Products.Commands.UpdateDescription;
using Alza_TZ.Infrastructure.Persistence;
using Alza_TZ.Application.Features.Products.Queries.GetAll;
using Alza_TZ.Application.Features.Products.Queries.GetById;
using Alza_TZ.Application.Features.Products.Queries.GetPaginated;
using Alza_TZ.Domain.Entities;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;
using Alza_TZ.Application.Common.DTOs;
using FluentValidation;

namespace Alza_TZ.Tests.Unit;

public class HandlersTests
{
    private readonly ProductsContext _context;
    private readonly Mock<IMapper> _mapperMock;
    private readonly Mock<ILogger<GetProductByIdHandler>> _loggerByIdMock;
    private readonly Mock<ILogger<GetPaginatedProductsHandler>> _loggerPaginatedMock;
    private readonly Mock<ILogger<UpdateProductDescriptionHandler>> _loggerUpdateMock;
    private readonly Mock<IValidator<UpdateProductDescriptionCommand>> _validatorMock;

    public HandlersTests()
    {
        var options = new DbContextOptionsBuilder<ProductsContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        
        _context = new ProductsContext(options);
        _context.Database.EnsureCreated();
        
        _mapperMock = new Mock<IMapper>();
        _loggerByIdMock = new Mock<ILogger<GetProductByIdHandler>>();
        _loggerPaginatedMock = new Mock<ILogger<GetPaginatedProductsHandler>>();
        _loggerUpdateMock = new Mock<ILogger<UpdateProductDescriptionHandler>>();
        _validatorMock = new Mock<IValidator<UpdateProductDescriptionCommand>>();

        // Setup Validator default to Valid
        _validatorMock.Setup(v => v.ValidateAsync(It.IsAny<UpdateProductDescriptionCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new FluentValidation.Results.ValidationResult());

        // Common Mapper Setup
        _mapperMock.Setup(m => m.ConfigurationProvider)
            .Returns(new MapperConfiguration(cfg => {
                cfg.CreateMap<Product, ProductResponse>(); 
            }));
        _mapperMock.Setup(m => m.Map<ProductResponse>(It.IsAny<Product>()))
            .Returns((Product s) => s == null ? null : new ProductResponse { Id = s.Id, Name = s.Name, Description = s.Description, ImgUri = s.ImgUri, Price = s.Price});
    }

    [Fact]
    public async Task GetAllProductsHandler_ReturnsAllProducts()
    {
        var handler = new GetAllProductsHandler(_context, _mapperMock.Object);
        var result = await handler.Handle(new GetAllProductsQuery(), CancellationToken.None);
        Assert.Equal(10, result.Count);
    }

    [Fact]
    public async Task GetProductByIdHandler_ReturnsProduct_WhenExists()
    {
        var handler = new GetProductByIdHandler(_context, _mapperMock.Object, _loggerByIdMock.Object);
        var result = await handler.Handle(new GetProductByIdQuery(1), CancellationToken.None);
        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
    }

    [Fact]
    public async Task GetProductByIdHandler_ReturnsNull_WhenNotExists()
    {
        var handler = new GetProductByIdHandler(_context, _mapperMock.Object, _loggerByIdMock.Object);
        var result = await handler.Handle(new GetProductByIdQuery(999), CancellationToken.None);
        Assert.Null(result);
    }

    [Fact]
    public async Task GetPaginatedProductsHandler_ReturnsCorrectPage()
    {
        var handler = new GetPaginatedProductsHandler(_context, _mapperMock.Object, _loggerPaginatedMock.Object);
        var query = new GetPaginatedProductsQuery(1, 5);
        
        var result = await handler.Handle(query, CancellationToken.None);
        
        Assert.Equal(5, result.Items.Count);
        Assert.Equal(10, result.TotalItems);
        Assert.Equal(1, result.PageNumber);
    }

    [Fact]
    public async Task UpdateProductDescriptionHandler_UpdatesDescription_WhenExists()
    {
        var handler = new UpdateProductDescriptionHandler(_context, _loggerUpdateMock.Object, _validatorMock.Object);
        var command = new UpdateProductDescriptionCommand(1, "New Description");

        await handler.Handle(command, CancellationToken.None);

        var product = await _context.Products.FindAsync(1);
        Assert.Equal("New Description", product!.Description);
    }

    [Fact]
    public async Task UpdateProductDescriptionHandler_ThrowsKeyNotFound_WhenNotExists()
    {
        var handler = new UpdateProductDescriptionHandler(_context, _loggerUpdateMock.Object, _validatorMock.Object);
        var command = new UpdateProductDescriptionCommand(999, "New Description");

        await Assert.ThrowsAsync<KeyNotFoundException>(() => handler.Handle(command, CancellationToken.None));
    }
}
