using System.Reflection;
using System.Security.Claims;
using System.Text;
using FluentValidation;
using GroceryStore.API.Filters;
using GroceryStore.API.Middleware;
using GroceryStore.API.Services;
using GroceryStore.Core.Common;
using GroceryStore.Core.Repository;
using GroceryStore.Core.Services;
using GroceryStore.Infra.Auth;
using GroceryStore.Infra.Common;
using GroceryStore.Infra.Repository;
using GroceryStore.Infra.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using FluentValidation;
using GalaxyTraining.Core.DTOs.Category;
using GalaxyTraining.Core.Validators.Category;
using GalaxyTraining.Infra.Services;
using GalaxyTraining.Core.DTOs.Unit;
using GalaxyTraining.Core.Validators.Unit;
using GalaxyTraining.Core.DTOs.OrderItem;
using GalaxyTraining.Core.Validators.OrderItem;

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

// FluentValidation validators
builder.Services.AddValidatorsFromAssembly(typeof(ApiResponse<>).Assembly);

// JWT Options + Validation on Startup
builder.Services
    .AddOptions<JwtOptions>()
    .Bind(builder.Configuration.GetSection(JwtOptions.SectionName))
    .ValidateDataAnnotations()
    .Validate(o => Encoding.UTF8.GetByteCount(o.SecretKey) >= 32, "Jwt:SecretKey must be at least 32 bytes.")
    .ValidateOnStart();

var jwtOptions = builder.Configuration
    .GetSection(JwtOptions.SectionName)
    .Get<JwtOptions>() ?? new JwtOptions();

// Authentication & Authorization (JWT Bearer + RBAC)
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtOptions.Issuer,
            ValidAudience = jwtOptions.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.SecretKey)),
            RoleClaimType = ClaimTypes.Role,
            NameClaimType = ClaimTypes.Name,
            ClockSkew = TimeSpan.Zero
        };

        options.Events = new JwtBearerEvents
        {
            OnChallenge = async context =>
            {
                context.HandleResponse();
                var localization = context.HttpContext.RequestServices.GetRequiredService<ILocalizationService>();

                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                context.Response.ContentType = "application/json";

                var payload = ApiResponse<object>.Fail(
                    messageKey: "common.unauthorized",
                    message: localization.GetMessage("common.unauthorized"));

                await context.Response.WriteAsJsonAsync(payload);
            },
            OnForbidden = async context =>
            {
                var localization = context.HttpContext.RequestServices.GetRequiredService<ILocalizationService>();

                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                context.Response.ContentType = "application/json";

                var payload = ApiResponse<object>.Fail(
                    messageKey: "common.forbidden",
                    message: localization.GetMessage("common.forbidden"));

                await context.Response.WriteAsJsonAsync(payload);
            }
        };
    });

builder.Services.AddAuthorization();

// Database, Auth & Repositories (DI)
builder.Services.AddScoped<IDbContext, DbContext>();
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IInventoryBatchRepository, InventoryBatchRepository>();
builder.Services.AddScoped<IInventoryBatchService, InventoryBatchService>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<IUnitRepository, UnitRepository>();
builder.Services.AddScoped<IOrderItemRepository, OrderItemRepository>();
builder.Services.AddScoped<IRoleRepository, RoleRepository>();
builder.Services.AddScoped<ILoginRepository, LoginRepository>();
builder.Services.AddScoped<IRoleService, RoleService>();
builder.Services.AddScoped<ILoginService, LoginService>();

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

    options.OperationFilter<AuthorizeOperationFilter>();
});

// Service
builder.Services.AddScoped<ICategoryService, CategoryService>();

// FluentValidation
builder.Services.AddScoped<
    IValidator<CreateCategoryDto>,
    CreateCategoryValidator>();

builder.Services.AddScoped<
    IValidator<UpdateCategoryDto>,
    UpdateCategoryValidator>();
// Unit Service
builder.Services.AddScoped<IUnitService, UnitService>();

// Unit Validators
builder.Services.AddScoped<
    IValidator<CreateUnitDto>,
    CreateUnitValidator>();

builder.Services.AddScoped<
    IValidator<UpdateUnitDto>,
    UpdateUnitValidator>();

// Service
builder.Services.AddScoped<
    IOrderItemService,
    OrderItemService>();

// Validators
builder.Services.AddScoped<
    IValidator<CreateOrderItemDto>,
    CreateOrderItemValidator>();

builder.Services.AddScoped<
    IValidator<UpdateOrderItemDto>,
    UpdateOrderItemValidator>();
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

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();