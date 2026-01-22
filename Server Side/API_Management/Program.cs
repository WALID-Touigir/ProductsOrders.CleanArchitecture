using Microsoft.Extensions.Configuration;
using DataAccess_Managment;
using API_Management.Models;
using BusinessLayer_Management;
using BL_ProductsManagement;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// Setting up the Connection String
string connectionString =
    builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new Exception("Connection string 'DefaultConnection' not found");

// 🔧 FIX: register services using factories
builder.Services.AddScoped<clsOrder>(sp =>
{
    return new clsOrder(connectionString);
});

builder.Services.AddScoped<clsProduct>(sp =>
{
    return new clsProduct(connectionString);
});

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();   // ✅ now this will NOT crash

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
