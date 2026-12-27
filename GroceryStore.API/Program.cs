
using GroceryStore.Core.Common;
using GroceryStore.Core.Repository;
using GroceryStore.Infra.Common;
<<<<<<< HEAD
=======
using GroceryStore.Infra.Repository;
using GalaxyTraining.Core.Repository;
using GalaxyTraining.Infra.Repository;
>>>>>>> origin/feature/repo-product

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<IDbContext, DbContext>();
<<<<<<< HEAD
=======
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<IUnitRepository, UnitRepository>();
builder.Services.AddScoped<IOrderItemRepository, OrderItemRepository>();
>>>>>>> origin/feature/repo-product
var app = builder.Build();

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
