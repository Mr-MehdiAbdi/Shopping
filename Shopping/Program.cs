using DomainModel.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
string cnnstr = builder.Configuration["ConnectionStrings"] ?? throw new InvalidOperationException("ConnectionStrings is missing.");
builder.Services.AddDbContext<ShoppingContext>(optionsAction =>
{ optionsAction.UseSqlServer(cnnstr); }, ServiceLifetime.Scoped);



var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
