using Alza_TZ.Data;
using Alza_TZ.Middleware;
using Alza_TZ.Servises;
using Asp.Versioning;
using Asp.Versioning.ApiExplorer;
using DotNetEnv;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

// Load environment variables from .env file
Env.Load();

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle

//Db connection
var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection") 
    ?? builder.Configuration.GetConnectionString("DefaultConnection");

//DbContext
builder.Services.AddDbContext<Alza_TZ.Data.ProductsContext>(options =>
    options.UseSqlServer(connectionString));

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

//Mapping
builder.Services.AddAutoMapper(typeof(Program).Assembly);

//DI
builder.Services.AddScoped<IProductServise, ProductServise>();
builder.Services.AddControllers();

var app = builder.Build();
// Ensure database is created and migrations are applied
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ProductsContext>();
        context.Database.Migrate();
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while migrating the database.");
    }
}

// Exception handling middleware
app.UseMiddleware<ExceptionHandlingMiddleware>();

//Logging middleware
app.UseMiddleware<RequestLoggingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseSwagger();

app.UseSwaggerUI(c =>
{
    var provider = app.Services.GetRequiredService<IApiVersionDescriptionProvider>();

    foreach (var description in provider.ApiVersionDescriptions)
    {
        var url = $"/swagger/{description.GroupName}/swagger.json";
        var name = $"Products API {description.ApiVersion}";
        c.SwaggerEndpoint(url, name);
    }
});

app.UseHttpsRedirection();
app.MapControllers();
app.Run();

