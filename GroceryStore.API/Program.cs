using FluentValidation;
using GroceryStore.API.Filters;
using GroceryStore.API.Middleware;
using GroceryStore.API.Services;
using GroceryStore.Core.Common;
using GroceryStore.Core.Repository;
using GroceryStore.Infra.Common;
using GroceryStore.Infra.Repository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// Controllers + FluentValidation Action Filter (equivalent to NestJS ValidationPipe)
builder.Services.AddControllers(options =>
{
    options.Filters.Add<ValidationFilter>();
});

builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.SuppressModelStateInvalidFilter = true;
});

// Localization (ar.json / en.json)
builder.Services.AddSingleton<ILocalizationService, JsonLocalizationService>();

// FluentValidation Validators (enable once validators exist in GroceryStore.Core)
// builder.Services.AddValidatorsFromAssembly(typeof(ApiResponse<>).Assembly);

// Database & Repositories (DI)
builder.Services.AddScoped<IDbContext, DbContext>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IInventoryBatchRepository, InventoryBatchRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<IUnitRepository, UnitRepository>();
builder.Services.AddScoped<IOrderItemRepository, OrderItemRepository>();
builder.Services.AddScoped<IRoleRepository, RoleRepository>();
builder.Services.AddScoped<ILoginRepository, LoginRepository>();

// Swagger / OpenAPI + XML Docs + Bearer Auth
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "GroceryStore API", Version = "v1" });

    var xmlFilename = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFilename);
    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath);
    }

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter: Bearer {your JWT token}"
    });

    // يضع القفل في Swagger فقط على الـ Controllers/Actions التي تحمل [Authorize]
    options.OperationFilter<AuthorizeOperationFilter>();
});

var app = builder.Build();

// Global Exception Handler (must be first in the pipeline)
app.UseMiddleware<GlobalExceptionMiddleware>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// TICKET-18 will add: app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();