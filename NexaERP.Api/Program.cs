using Microsoft.EntityFrameworkCore;
using NexaERP.Application.Interfaces;
using NexaERP.Application.Services;
using NexaERP.Infrastructure.Data;
using NexaERP.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ১. Database Context রেজিস্ট্রেশন
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// ২. Dependency Injection রেজিস্ট্রেশন (Scope মানে প্রতিটি API রিকোয়েস্টের জন্য একটি নতুন অবজেক্ট তৈরি হবে)
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<CategoryService>();

builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<ProductService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();