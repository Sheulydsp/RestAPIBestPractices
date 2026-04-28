using Microsoft.EntityFrameworkCore;
using RestAPIBestPractices.Infrastructure.Data;
using RestAPIBestPractices.Infrastructure.Repositories;
using RestAPIBestPractices.Application.Interfaces.Repositories;
using RestAPIBestPractices.Application.Interfaces.Services;
using RestAPIBestPractices.Application.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();


// Register DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

// Register Repository
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();

// Register Service
builder.Services.AddScoped<ICategoryService, CategoryService>();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
//builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    //app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
