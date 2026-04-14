using Microsoft.EntityFrameworkCore;
using WarehouseTracker.Business.Services;
using WarehouseTracker.Data.Context;
using WarehouseTracker.Data.Repositories;
using WarehouseTracker.Data.Seed;

var builder = WebApplication.CreateBuilder(args);

// Veritabanı bağlantısı
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Repository'leri kaydet
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IBoxRepository, BoxRepository>();

// Service'leri kaydet
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IBoxService, BoxService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Veritabanını otomatik oluştur ve seed data yükle
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    context.Database.EnsureCreated();
    SeedData.Initialize(context);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();