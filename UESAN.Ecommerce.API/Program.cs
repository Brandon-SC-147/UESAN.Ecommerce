using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using UESAN.Ecommerce.CORE.Core.Interfaces;
using UESAN.Ecommerce.CORE.Infrastructure.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var _configuration = builder.Configuration;
var connectionString = _configuration.GetConnectionString("DevConnetion");

builder.Services.AddTransient<ICategoryRepository, ICategoryRepository>();



builder.Services.AddDbContext<StoreDbContext> (options =>
    options.UseSqlServer(connectionString));

//Build Services with MySql:
//var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
//builder.Services.AddDbContext<StoreDbContext> (options => options.UseNpSQL(connectionString));

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
