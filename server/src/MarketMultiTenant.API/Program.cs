using MarketMultiTenant.API;
using MarketMultiTenant.API.Initialization;
using MarketMultiTenant.API.Middlewares;
using MarketMultiTenant.Application.Services;
using MarketMultiTenant.Domain.Entities;
using MarketMultiTenant.Domain.Repositories;
using MarketMultiTenant.Infrastructure.Data;
using MarketMultiTenant.Infrastructure.Multitenancy;
using MarketMultiTenant.Infrastructure.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using System.Threading;

var builder = WebApplication.CreateBuilder(args);

// ========== CONFIGURAÇÕES DE SERVIÇOS ==========

// Database - PostgreSQL
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// MasterDbContext (Schema público - gerencia tenants e usuários)
builder.Services.AddDbContext<MasterDbContext>(options =>
    options.UseNpgsql(connectionString));

// Identity Configuration
builder.Services.AddIdentity<ApplicationUser, ApplicationRole>(options =>
{
    // Password settings
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 8;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;

    // Lockout settings
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.AllowedForNewUsers = true;

    // User settings
    options.User.RequireUniqueEmail = true;
    options.User.AllowedUserNameCharacters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+";

    // Sign in settings
    options.SignIn.RequireConfirmedEmail = false; // Para desenvolvimento
    options.SignIn.RequireConfirmedAccount = false;
})
.AddEntityFrameworkStores<MasterDbContext>()
.AddDefaultTokenProviders();

// JWT Configuration
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"] ?? "MarketMultiTenant",
        ValidAudience = builder.Configuration["Jwt:Audience"] ?? "MarketMultiTenant",
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"] ?? "default-secret-key-for-development-only-change-in-production"))
    };
});

// Authorization policies
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy => policy.RequireRole(UserRoles.Admin));
    options.AddPolicy("ManagerOrAdmin", policy => policy.RequireRole(UserRoles.Admin, UserRoles.Manager));
    options.AddPolicy("EmployeeOrAbove", policy => policy.RequireRole(UserRoles.Admin, UserRoles.Manager, UserRoles.Employee));

    options.AddPolicy("AdminTenantOnly", policy => policy.RequireRole(UserRoles.AdminTenant));
    options.AddPolicy("ManagerOrAdminTenant", policy => policy.RequireRole(UserRoles.AdminTenant, UserRoles.Manager));
    options.AddPolicy("EmployeeOrAboveTenant", policy => policy.RequireRole(UserRoles.AdminTenant, UserRoles.Manager, UserRoles.Employee));
});

// TenantDbContext Factory (Schema dinâmico por tenant)
builder.Services.AddScoped<ITenantDbContextFactory, TenantDbContextFactory>();

// Multitenancy Context
builder.Services.AddScoped<ITenantContext, TenantContext>();
builder.Services.AddScoped<ITenantResolver, TenantResolver>();

// Data Seeder
builder.Services.AddScoped<TenantDataSeeder>();

// Initializers
builder.Services.AddScoped<TenantInitializer>();
builder.Services.AddScoped<DatabaseInitializer>();
builder.Services.AddScoped<RoleInitializer>();

// Repositories
builder.Services.AddScoped<ITenantRepository, TenantRepository>();
builder.Services.AddScoped<IUserTenantRepository, UserTenantRepository>();

// Repositórios Tenant (usando factory) - TRANSIENT para garantir novo contexto a cada uso
builder.Services.AddTransient<IUnitOfWork>(provider =>
{
    var tenantContext = provider.GetRequiredService<ITenantContext>();
    var factory = provider.GetRequiredService<ITenantDbContextFactory>();
    var logger = provider.GetRequiredService<ILogger<Program>>();

    logger.LogDebug("Criando IUnitOfWork - TenantId do contexto: {TenantId}", tenantContext.TenantId);

    if (string.IsNullOrEmpty(tenantContext.TenantId))
    {
        logger.LogError("TenantId está vazio!");
        throw new InvalidOperationException("TenantId não foi definido. Certifique-se de enviar o header X-Tenant-Id.");
    }

    logger.LogDebug("Chamando factory.CreateDbContextAsync para tenant: {TenantId}", tenantContext.TenantId);
    var dbContext = factory.CreateDbContextAsync(tenantContext.TenantId).Result;
    logger.LogDebug("DbContext criado - Instance: {InstanceId} | Schema: {SchemaName}", dbContext.InstanceId, dbContext.SchemaName);

    return new UnitOfWork(dbContext);
});

// Application Services
builder.Services.AddScoped<IProdutoService, ProdutoService>();
builder.Services.AddScoped<IClienteService, ClienteService>();
builder.Services.AddScoped<IPedidoService, PedidoService>();
builder.Services.AddScoped<IAuthService, AuthServiceMultiTenant>();
builder.Services.AddScoped<IUserManagementService, UserManagementService>();



builder.Services.AddScoped<ITenantService>(provider =>
{
    var tenantRepository = provider.GetRequiredService<ITenantRepository>();
    var tenantResolver = provider.GetRequiredService<ITenantResolver>();
    var contextFactory = provider.GetRequiredService<ITenantDbContextFactory>();
    var configuration = provider.GetRequiredService<IConfiguration>();
    var masterContext = provider.GetRequiredService<MasterDbContext>();
    var dataSeeder = provider.GetRequiredService<TenantDataSeeder>();

    return new TenantService(tenantRepository, tenantResolver, contextFactory, configuration, masterContext, dataSeeder);
});

// Controllers
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull;
        options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
    });

// Add routing configuration for lowercase URLs
builder.Services.AddRouting(options =>
{
    options.LowercaseUrls = true;
    options.LowercaseQueryStrings = false;
});

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Supermercado API - Multitenancy (Clean Architecture)",
        Version = "v1",
        Description = "API REST com arquitetura multitenancy por schema, seguindo princípios SOLID e Clean Architecture",
        Contact = new OpenApiContact
        {
            Name = "Seu Nome",
            Email = "contato@supermercadoapi.com"
        }
    });

    // Configurar JWT Bearer Authentication no Swagger
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });

    // Incluir comentários XML (opcional)
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        c.IncludeXmlComments(xmlPath);
    }

    // Adicionar header X-Tenant-Id para controllers específicas
    c.OperationFilter<TenantHeaderOperationFilter>();
});

// Health Checks
builder.Services.AddHealthChecks()
    .AddNpgSql(connectionString!, name: "PostgreSQL");

var app = builder.Build();

// ========== INICIALIZAÇÃO DO BANCO DE DADOS ==========

using (var scope = app.Services.CreateScope())
{
    var databaseInitializer = scope.ServiceProvider.GetRequiredService<DatabaseInitializer>();
    await databaseInitializer.InitializeAsync();

    // Criar tenants iniciais
    var tenantInitializer = scope.ServiceProvider.GetRequiredService<TenantInitializer>();
    await tenantInitializer.InitializeAsync();
}

// ========== MIDDLEWARE PIPELINE ==========

// Exception Handler
app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        context.Response.StatusCode = StatusCodes.Status400BadRequest;
        context.Response.ContentType = "application/json";
        var errorResponse = new { error = "Ocorreu um erro interno." };
        await context.Response.WriteAsync(System.Text.Json.JsonSerializer.Serialize(errorResponse));
    });
});

// Swagger (Desenvolvimento e Produção)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Supermercado API v1");
        c.RoutePrefix = "swagger"; // Swagger em /swagger
    });
}
else
{
    // Swagger em produção (opcional - comentar se não desejar)
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Supermercado API v1");
    });
}

// HTTPS Redirection
app.UseHttpsRedirection();

// CORS
app.UseCors("AllowAll");

// Authentication & Authorization
app.UseAuthentication();
app.UseAuthorization();

// Middleware de resolução de tenant (AGORA: Depois da autenticação para ler claims JWT)
app.UseMiddleware<TenantMiddleware>();

// Health Check Endpoint
app.MapHealthChecks("/health");

// Controllers
app.MapControllers();

// Endpoint de informações da API
app.MapGet("/", () => new
{
    api = "Supermercado API - Multitenancy",
    version = "1.0.0",
    architecture = "Clean Architecture + SOLID",
    multitenancy = "Schema-based",
    database = "PostgreSQL",
    swagger = "/swagger",
    health = "/health"
});

app.Logger.LogInformation("🚀 Aplicação iniciada com sucesso!");
app.Logger.LogInformation("📚 Swagger UI disponível em: {Url}", app.Environment.IsDevelopment() ? "http://localhost:5000" : "/swagger");

app.Run();