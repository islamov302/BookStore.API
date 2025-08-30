using BookStare.Core.Abstractions;
using BookStare.DataAccess;
using BookStare.DataAccess.Repositories;
using BookStore.Applications.Services;
using BookStore.Core.Abstractions;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddDbContext<BookStoreDbContext>(
    
    options =>
    {
        options.UseNpgsql(builder.Configuration.GetConnectionString(nameof(BookStoreDbContext)));
    }
    
    );

builder.Services.AddScoped<IBooksServices, BooksServices>();
builder.Services.AddScoped<IBooksRepository, BooksRepository>();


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
