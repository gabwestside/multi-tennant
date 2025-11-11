# Guia de Migração - Sistema Multi-Tenant de Usuários

## Passo 1: Atualizar Dependências no Program.cs

Localize o arquivo `src/MarketMultiTenant.API/Program.cs` e atualize o registro de serviços:

```csharp
// ANTES
services.AddScoped<IAuthService, AuthService>();

// DEPOIS - Escolha uma das opções:

// Opção 1: Usar o novo serviço multi-tenant
services.AddScoped<IAuthService, AuthServiceMultiTenant>();

// Opção 2: Manter ambos e escolher qual usar
services.AddScoped<AuthService>(); // Serviço antigo
services.AddScoped<AuthServiceMultiTenant>(); // Novo serviço
services.AddScoped<IAuthService>(provider => 
    provider.GetRequiredService<AuthServiceMultiTenant>()); // Usar o novo como padrão
```

Adicionar o novo repositório:

```csharp
services.AddScoped<IUserTenantRepository, UserTenantRepository>();
```

## Passo 2: Criar e Aplicar Migration

```powershell
# Navegar para o diretório do projeto API
cd src/MarketMultiTenant.API

# Criar a migration
dotnet ef migrations add AddUserTenantMultiTenancy `
    --project ../MarketMultiTenant.Infrastructure `
    --startup-project . `
    --context MasterDbContext

# Revisar a migration gerada
# Verifique o arquivo em: src/MarketMultiTenant.Infrastructure/Migrations/

# Aplicar a migration ao banco de dados
dotnet ef database update `
    --project ../MarketMultiTenant.Infrastructure `
    --startup-project . `
    --context MasterDbContext
```

## Passo 3: Migrar Dados Existentes (Se Aplicável)

Se você já tem usuários no sistema antigo, crie um script de migração de dados:

```sql
-- Script para migrar usuários existentes para o novo modelo

-- 1. Para cada usuário existente, criar um UserTenant
INSERT INTO public.user_tenants (
    identifier,
    application_user_id,
    tenant_id,
    password_hash,
    role,
    created_at,
    is_active
)
SELECT 
    gen_random_uuid() as identifier,
    u."Id" as application_user_id,
    u."TenantId" as tenant_id,
    u."PasswordHash" as password_hash,
    COALESCE(
        (SELECT "RoleId" FROM "AspNetUserRoles" WHERE "UserId" = u."Id" LIMIT 1),
        'Customer'
    ) as role,
    u."CreatedAt" as created_at,
    u."IsActive" as is_active
FROM "AspNetUsers" u
WHERE NOT EXISTS (
    SELECT 1 FROM user_tenants ut 
    WHERE ut.application_user_id = u."Id" 
    AND ut.tenant_id = u."TenantId"
);

-- 2. Verificar migração
SELECT 
    u."Email",
    u."FirstName",
    u."LastName",
    ut.role,
    t.nome as tenant_name,
    ut.is_active
FROM "AspNetUsers" u
LEFT JOIN user_tenants ut ON u."Id" = ut.application_user_id
LEFT JOIN tenants t ON ut.tenant_id = t.id;
```

## Passo 4: Testar a Autenticação

### Teste 1: Criar Admin Global

```bash
curl -X POST http://localhost:5000/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "email": "admin@global.com",
    "password": "Admin@123",
    "confirmPassword": "Admin@123",
    "firstName": "Admin",
    "lastName": "Global",
    "role": "Admin"
  }'
```

### Teste 2: Criar usuário no Tenant A

Primeiro, obtenha o identificador de um tenant:
```bash
curl -X GET http://localhost:5000/api/tenants
```

Depois, registre o usuário:
```bash
curl -X POST http://localhost:5000/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "email": "user@example.com",
    "password": "TenantA@123",
    "confirmPassword": "TenantA@123",
    "firstName": "User",
    "lastName": "TenantA",
    "tenantIdentifier": "GUID-DO-TENANT-A",
    "role": "Manager"
  }'
```

### Teste 3: Criar mesmo usuário no Tenant B (senha diferente)

```bash
curl -X POST http://localhost:5000/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "email": "user@example.com",
    "password": "TenantB@456",
    "confirmPassword": "TenantB@456",
    "firstName": "User",
    "lastName": "TenantB",
    "tenantIdentifier": "GUID-DO-TENANT-B",
    "role": "Employee"
  }'
```

### Teste 4: Login como Admin Global

```bash
curl -X POST http://localhost:5000/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "email": "admin@global.com",
    "password": "Admin@123"
  }'
```

### Teste 5: Login no Tenant A

```bash
curl -X POST http://localhost:5000/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "email": "user@example.com",
    "password": "TenantA@123",
    "tenantIdentifier": "GUID-DO-TENANT-A"
  }'
```

### Teste 6: Login no Tenant B (mesma pessoa, senha diferente)

```bash
curl -X POST http://localhost:5000/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "email": "user@example.com",
    "password": "TenantB@456",
    "tenantIdentifier": "GUID-DO-TENANT-B"
  }'
```

## Passo 5: Atualizar Middleware de Tenant (Opcional)

Se você tem um middleware de tenant, pode precisar atualizar para ler do token JWT:

```csharp
public class TenantMiddleware
{
    private readonly RequestDelegate _next;

    public TenantMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, ITenantService tenantService)
    {
        // Tentar obter tenant do token JWT
        var tenantId = context.User?.FindFirst("tenantId")?.Value;
        
        if (!string.IsNullOrEmpty(tenantId))
        {
            await tenantService.SetTenantAsync(tenantId);
        }
        // Fallback para header se não houver token
        else if (context.Request.Headers.TryGetValue("X-Tenant-Id", out var tenantIdFromHeader))
        {
            await tenantService.SetTenantAsync(tenantIdFromHeader!);
        }

        await _next(context);
    }
}
```

## Passo 6: Validar e Monitorar

1. **Verificar tabelas criadas**:
   ```sql
   SELECT * FROM user_tenants;
   ```

2. **Verificar índices**:
   ```sql
   SELECT * FROM pg_indexes WHERE tablename = 'user_tenants';
   ```

3. **Monitorar logs** durante os primeiros logins

4. **Testar cenários de erro**:
   - Login com senha errada
   - Login em tenant inexistente
   - Tentativa de criar Admin com tenant
   - Tentativa de criar role de tenant sem tenant

## Rollback (Se Necessário)

Se precisar reverter as mudanças:

```powershell
# Reverter última migration
dotnet ef database update <NOME_MIGRATION_ANTERIOR> `
    --project ../MarketMultiTenant.Infrastructure `
    --startup-project . `
    --context MasterDbContext

# Remover migration
dotnet ef migrations remove `
    --project ../MarketMultiTenant.Infrastructure `
    --startup-project . `
    --context MasterDbContext
```

## Checklist de Migração

- [ ] Backup do banco de dados
- [ ] Criar e revisar migration
- [ ] Aplicar migration em ambiente de desenvolvimento
- [ ] Migrar dados existentes (se aplicável)
- [ ] Atualizar Program.cs com novos serviços
- [ ] Testar registro de Admin global
- [ ] Testar registro de usuário em tenant
- [ ] Testar registro de mesmo usuário em múltiplos tenants
- [ ] Testar login em diferentes contextos
- [ ] Validar tokens JWT gerados
- [ ] Testar cenários de erro
- [ ] Atualizar documentação da API
- [ ] Deploy em staging
- [ ] Testes de integração
- [ ] Deploy em produção
