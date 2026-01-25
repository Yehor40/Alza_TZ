using Alza_TZ.Infrastructure.Persistence;
using Alza_TZ.Middleware;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
using Alza_TZ.Application.Common.Behaviors;
using Asp.Versioning;
using MediatR;
using Microsoft.OpenApi.Models;

public partial class Program
{
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        builder.Services.AddControllers();

        // Load configuration
        DotNetEnv.Env.Load();

        // Database
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
                               ?? builder.Configuration.GetConnectionString("DefaultConnection");

        builder.Services.AddDbContext<ProductsContext>(options =>
            options.UseSqlServer(connectionString));

        // Refactored Architecture: MediatR
        builder.Services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
            // cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
        });

        builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

        // Validators
        builder.Services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        // AutoMapper (Keep existing if used, though MediatR might replace some needs, strictly following plan to keep what's working)
        builder.Services.AddAutoMapper(Assembly.GetExecutingAssembly());

        // Swagger
        //api versioning and explorer for versioning
        builder.Services.AddApiVersioning(options =>
        {
            options.AssumeDefaultVersionWhenUnspecified = true;
            options.ApiVersionReader = new UrlSegmentApiVersionReader();
            options.DefaultApiVersion = new ApiVersion(1, 0);
            options.ReportApiVersions = true;
        }).AddApiExplorer(options =>
        {
            options.GroupNameFormat = "'v'V";
            options.SubstituteApiVersionInUrl = true;
        });

        //swagger
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Product API",
                Version = "1.0",
                Description = "Simple API to manage products"
            });
            options.SwaggerDoc("v2", new OpenApiInfo
            {
                Title = "Product API",
                Version = "2.0",
                Description = "Simple API to manage products with pagination"
            });

            // Include XML comments if file exists
            var xmlFile = Path.Combine(System.AppContext.BaseDirectory, "Alza_TZ.xml");
            if (File.Exists(xmlFile))
            {
                options.IncludeXmlComments(xmlFile);
            }

            options.EnableAnnotations();
            options.CustomSchemaIds(type => type.FullName);
        });

        var app = builder.Build();

        // Middleware
        app.UseMiddleware<RequestLoggingMiddleware>();
        app.UseMiddleware<ExceptionHandlingMiddleware>();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI(options =>
            {
                options.SwaggerEndpoint("/swagger/v1/swagger.json", "Product API V1");
                options.SwaggerEndpoint("/swagger/v2/swagger.json", "Product API V2");
            });
        }

        // Ensure Database is Created/Seeded
        using (var scope = app.Services.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<ProductsContext>();
        }

        app.UseHttpsRedirection();

        app.UseAuthorization();

        app.MapControllers();

        app.Run();
    }
}