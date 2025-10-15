using Microsoft.EntityFrameworkCore;
using Northwind.Api.Auth;
using Northwind.Api.Data;
using Northwind.Api.Endpoints;
using Northwind.Api.Extensions;
using Northwind.Api.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Database
builder.Services.AddDbContext<NorthwindContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("NorthwindDb")));

// Repositories
builder.Services.AddScoped<ICustomersRepository, CustomersRepository>();

// Authentication & Authorization
builder.Services.AddAuthentication().AddJwtBearer();
builder.Services.AddNorthwindAuthorization();

// CORS
builder.Services.AddNorthwindCors();

// Swagger
builder.Services.AddNorthwindSwagger();

var app = builder.Build();

// Error handling
if (!app.Environment.IsDevelopment())
{
    app.UseErrorHandler();
}

// Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

// Map endpoints
app.MapCustomersEndpoints();

app.Run();

public partial class Program { }
