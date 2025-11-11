# Instruções de Configuração - Program.cs

## Alterações Necessárias no Program.cs

### 1. Localizar e Substituir o Registro do AuthService

Procure no arquivo `src/MarketMultiTenant.API/Program.cs` a linha onde o `IAuthService` é registrado:

```csharp
// ANTES (remover ou comentar)
services.AddScoped<IAuthService, AuthService>();
```

Substitua por:

```csharp
// DEPOIS - Usar o novo serviço multi-tenant
services.AddScoped<IAuthService, AuthServiceMultiTenant>();
```

### 2. Adicionar Registro do Repositório UserTenant

Adicione logo após o registro do AuthService:

```csharp
// Repositório para UserTenant
services.AddScoped<IUserTenantRepository, UserTenantRepository>();
```

**IMPORTANTE**: Você precisa criar a implementação do `UserTenantRepository` na camada de Infrastructure.

### 3. Exemplo Completo da Seção de Serviços

```csharp
// Serviços de Aplicação
builder.Services.AddScoped<IAuthService, AuthServiceMultiTenant>();
builder.Services.AddScoped<ITenantService, TenantService>();
builder.Services.AddScoped<IClienteService, ClienteService>();
builder.Services.AddScoped<IProdutoService, ProdutoService>();
builder.Services.AddScoped<IPedidoService, PedidoService>();
builder.Services.AddScoped<IUserManagementService, UserManagementService>();

// Repositórios
builder.Services.AddScoped<ITenantRepository, TenantRepository>();
builder.Services.AddScoped<IClienteRepository, ClienteRepository>();
builder.Services.AddScoped<IProdutoRepository, ProdutoRepository>();
builder.Services.AddScoped<IPedidoRepository, PedidoRepository>();
builder.Services.AddScoped<IUserTenantRepository, UserTenantRepository>(); // NOVO
```

## 4. Criar UserTenantRepository

Crie o arquivo `src/MarketMultiTenant.Infrastructure/Repositories/UserTenantRepository.cs`:

```csharp
using MarketMultiTenant.Domain.Entities;
using MarketMultiTenant.Domain.Repositories;
using MarketMultiTenant.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace MarketMultiTenant.Infrastructure.Repositories
{
    public class UserTenantRepository : IUserTenantRepository
    {
        private readonly MasterDbContext _context;

        public UserTenantRepository(MasterDbContext context)
        {
            _context = context;
        }

        public async Task<UserTenant?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
        {
            return await _context.UserTenants
                .Include(ut => ut.ApplicationUser)
                .Include(ut => ut.Tenant)
                .FirstOrDefaultAsync(ut => ut.Id == id, cancellationToken);
        }

        public async Task<UserTenant?> GetByIdentifierAsync(Guid identifier, CancellationToken cancellationToken = default)
        {
            return await _context.UserTenants
                .Include(ut => ut.ApplicationUser)
                .Include(ut => ut.Tenant)
                .FirstOrDefaultAsync(ut => ut.Identifier == identifier, cancellationToken);
        }

        public async Task<UserTenant?> GetByUserAndTenantAsync(long userId, long? tenantId, CancellationToken cancellationToken = default)
        {
            return await _context.UserTenants
                .Include(ut => ut.ApplicationUser)
                .Include(ut => ut.Tenant)
                .FirstOrDefaultAsync(ut => ut.ApplicationUserId == userId && ut.TenantId == tenantId, cancellationToken);
        }

        public async Task<IEnumerable<UserTenant>> GetByUserIdAsync(long userId, CancellationToken cancellationToken = default)
        {
            return await _context.UserTenants
                .Include(ut => ut.ApplicationUser)
                .Include(ut => ut.Tenant)
                .Where(ut => ut.ApplicationUserId == userId)
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<UserTenant>> GetByTenantIdAsync(long tenantId, CancellationToken cancellationToken = default)
        {
            return await _context.UserTenants
                .Include(ut => ut.ApplicationUser)
                .Include(ut => ut.Tenant)
                .Where(ut => ut.TenantId == tenantId)
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<UserTenant>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _context.UserTenants
                .Include(ut => ut.ApplicationUser)
                .Include(ut => ut.Tenant)
                .ToListAsync(cancellationToken);
        }

        public async Task<UserTenant> AddAsync(UserTenant userTenant, CancellationToken cancellationToken = default)
        {
            _context.UserTenants.Add(userTenant);
            await _context.SaveChangesAsync(cancellationToken);
            return userTenant;
        }

        public async Task UpdateAsync(UserTenant userTenant, CancellationToken cancellationToken = default)
        {
            userTenant.UpdatedAt = DateTime.UtcNow;
            _context.UserTenants.Update(userTenant);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task DeleteAsync(long id, CancellationToken cancellationToken = default)
        {
            var userTenant = await GetByIdAsync(id, cancellationToken);
            if (userTenant != null)
            {
                _context.UserTenants.Remove(userTenant);
                await _context.SaveChangesAsync(cancellationToken);
            }
        }

        public async Task<bool> ExistsAsync(long userId, long? tenantId, CancellationToken cancellationToken = default)
        {
            return await _context.UserTenants
                .AnyAsync(ut => ut.ApplicationUserId == userId && ut.TenantId == tenantId, cancellationToken);
        }
    }
}
```

## 5. Verificar Configuração do JWT

Certifique-se de que o JWT está configurado corretamente para ler as claims:

```csharp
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
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"] ?? "default-secret-key"))
    };
});
```

## 6. Verificar appsettings.json

Certifique-se de que as configurações JWT estão presentes:

```json
{
  "Jwt": {
    "Key": "sua-chave-secreta-muito-segura-aqui-com-pelo-menos-32-caracteres",
    "Issuer": "MarketMultiTenant",
    "Audience": "MarketMultiTenant"
  }
}
```

## 7. Aplicar Migrations

Após fazer as alterações acima:

```powershell
# Navegar para a pasta da API
cd src/MarketMultiTenant.API

# Criar a migration
dotnet ef migrations add AddUserTenantMultiTenancy `
    --project ../MarketMultiTenant.Infrastructure `
    --startup-project . `
    --context MasterDbContext

# Aplicar ao banco de dados
dotnet ef database update `
    --project ../MarketMultiTenant.Infrastructure `
    --startup-project . `
    --context MasterDbContext
```

## 8. Testar a Aplicação

```powershell
# Executar a aplicação
dotnet run --project src/MarketMultiTenant.API

# Ou
cd src/MarketMultiTenant.API
dotnet run
```

Acesse: `http://localhost:5000/swagger` para ver a documentação da API.

Use o arquivo `MarketMultiTenant.API.MultiTenant.http` para testes.

## Checklist de Configuração

- [ ] AuthService substituído por AuthServiceMultiTenant no Program.cs
- [ ] IUserTenantRepository registrado no DI container
- [ ] UserTenantRepository implementado na camada Infrastructure
- [ ] Migration criada e revisada
- [ ] Migration aplicada ao banco de dados
- [ ] Configuração JWT verificada
- [ ] Aplicação compilando sem erros
- [ ] Testes básicos realizados (registro, login)
- [ ] Swagger acessível e documentado

## Troubleshooting

### Erro: "Cannot resolve service for type IUserTenantRepository"
**Solução**: Verifique se você registrou o repositório no Program.cs

### Erro: "A foreign key constraint fails"
**Solução**: Certifique-se de que a migration foi aplicada corretamente

### Erro: "Token inválido"
**Solução**: Verifique se a chave JWT no appsettings.json está correta em ambos os lados

### Erro: "Tenant não encontrado"
**Solução**: Certifique-se de que o tenant existe e está ativo no banco de dados
