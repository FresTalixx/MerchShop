using Microsoft.EntityFrameworkCore.Sqlite;
using Microsoft.EntityFrameworkCore.Design;
using AutoMapper;
using FluentValidation;
using MerchShop.Models;
using MerchShop.Models.DTO;
using MerchShop.Models.Mapper;
using MerchShop.Models.Validation;
using MerchShop.Repositories;
using MerchShop.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<ApiDbContext>(options =>
    options.UseSqlite(connectionString));

builder.Services.AddScoped<ProductRepository>();
builder.Services.AddScoped<OrderRepository>();

builder.Services.AddScoped<ProductService>();
builder.Services.AddScoped<OrderService>();

builder.Services.AddScoped<ProductDtoValidator>();
builder.Services.AddScoped<IValidator<ProductDto>>(services =>
    services.GetRequiredService<ProductDtoValidator>());
builder.Services.AddScoped<OrderDtoValidation>();
builder.Services.AddScoped<IValidator<CreateOrderDto>>(services =>
    services.GetRequiredService<OrderDtoValidation>());

builder.Services.AddAutoMapper(
    c => c.LicenseKey = "YOUR_LICENSE_KEY",
    typeof(Program));

builder.Services.AddOpenApi();
builder.Services.AddControllers();

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

await using (var scope = app.Services.CreateAsyncScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApiDbContext>();
    await dbContext.Database.MigrateAsync();
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/openapi/v1.json", "My API V1");
        c.RoutePrefix = "swagger";
    });
}

app.Use(async (/*HttpContext*/ context, /*Func<Task>*/ next) =>
{
    var logMessage = $"[{DateTime.Now}] {context.Request.Method} {context.Request.Path} ip:{context.Connection.RemoteIpAddress}";
    Console.WriteLine(logMessage);
    
    await next(context);
});

app.MapControllers();

app.Run();

public partial class Program { }