# Sistema de Autenticação Multi-Tenant

## Visão Geral

Este projeto implementa um sistema de autenticação multi-tenant onde:

- **Um mesmo email pode ter senhas diferentes para diferentes tenants**
- **5 tipos de usuários:** Admin (global), AdminTenant, Manager, Employee, Customer
- **Admin é global** (não vinculado a nenhum tenant)
- **Outras roles são específicas por tenant**

## Arquitetura

### Entidades Principais

#### 1. ApplicationUser
Representa o usuário base identificado pelo **email único**.
- Um usuário pode ter acesso a múltiplos tenants
- Cada acesso a um tenant tem senha e role específicas

#### 2. UserTenant
Tabela de relacionamento que armazena:
- `ApplicationUserId`: Referência ao usuário (email)
- `TenantId`: Referência ao tenant (null para Admin global)
- `PasswordHash`: Senha específica para este tenant
- `Role`: Role específica neste tenant
- `IsActive`: Status do acesso
- `LastLoginAt`: Último login neste contexto

#### 3. Tenant
Representa um tenant do sistema

### Roles

```csharp
- Admin          // Role GLOBAL (TenantId = null)
- AdminTenant    // Administrador do tenant específico
- Manager        // Gerente do tenant
- Employee       // Funcionário do tenant
- Customer       // Cliente do tenant
```

## Fluxo de Autenticação

### 1. Registro de Usuário

#### Registro como Admin Global
```json
POST /api/auth/register
{
  "email": "admin@example.com",
  "password": "senha123",
  "confirmPassword": "senha123",
  "firstName": "João",
  "lastName": "Silva",
  "role": "Admin"
  // TenantIdentifier deve ser vazio ou ausente
}
```

#### Registro como AdminTenant do Tenant A
```json
POST /api/auth/register
{
  "email": "admin@example.com",
  "password": "senhaA123",
  "confirmPassword": "senhaA123",
  "firstName": "João",
  "lastName": "Silva",
  "tenantIdentifier": "guid-do-tenant-a",
  "role": "AdminTenant"
}
```

#### Registro como Manager do Tenant B (mesmo email, senha diferente)
```json
POST /api/auth/register
{
  "email": "admin@example.com",
  "password": "senhaB456",
  "confirmPassword": "senhaB456",
  "firstName": "João",
  "lastName": "Silva",
  "tenantIdentifier": "guid-do-tenant-b",
  "role": "Manager"
}
```

### 2. Login

#### Login como Admin Global
```json
POST /api/auth/login
{
  "email": "admin@example.com",
  "password": "senha123"
  // TenantIdentifier vazio ou ausente = login como Admin
}
```

#### Login no Tenant A
```json
POST /api/auth/login
{
  "email": "admin@example.com",
  "password": "senhaA123",
  "tenantIdentifier": "guid-do-tenant-a"
}
```

#### Login no Tenant B
```json
POST /api/auth/login
{
  "email": "admin@example.com",
  "password": "senhaB456",
  "tenantIdentifier": "guid-do-tenant-b"
}
```

## Cenários de Uso

### Cenário 1: Usuário com acesso a múltiplos tenants

**João** pode ter:
- Admin global (senha: `admin123`)
- AdminTenant no Tenant A (senha: `tenantA123`)
- Manager no Tenant B (senha: `tenantB456`)
- Customer no Tenant C (senha: `tenantC789`)

Cada login requer o email, senha específica do contexto, e o identificador do tenant (exceto para Admin).

### Cenário 2: Mesmo email, diferentes pessoas por tenant

**maria@email.com** pode ser:
- Uma pessoa no Tenant A (Employee)
- Outra pessoa no Tenant B (Manager)

Cada uma com suas próprias senhas e acessos independentes.

## Token JWT

O token gerado contém:
```json
{
  "sub": "user-identifier-guid",
  "email": "user@example.com",
  "role": "Manager",
  "tenantId": "tenant-identifier",
  "tenantName": "Nome do Tenant",
  "userTenantId": "123"
}
```

Para Admin global, `tenantId` não está presente no token.

## Validações Importantes

1. **Admin não pode ter tenant**
   - Se `role = Admin`, então `tenantIdentifier` deve ser vazio

2. **Outras roles DEVEM ter tenant**
   - Se `role != Admin`, então `tenantIdentifier` é obrigatório

3. **Unicidade de acesso**
   - Um usuário não pode ter mais de um registro para o mesmo tenant
   - Índice único em `(ApplicationUserId, TenantId)`

4. **Validação de senha por contexto**
   - Login verifica a senha específica do UserTenant
   - Senhas diferentes para tenants diferentes

## Migration

Para aplicar as mudanças no banco:

```powershell
# Criar migration
dotnet ef migrations add AddUserTenantMultiTenancy --project src/MarketMultiTenant.Infrastructure --startup-project src/MarketMultiTenant.API

# Aplicar migration
dotnet ef database update --project src/MarketMultiTenant.Infrastructure --startup-project src/MarketMultiTenant.API
```

## Configuração no Program.cs

Para usar o novo serviço de autenticação:

```csharp
// No Program.cs ou em um arquivo de configuração DI
services.AddScoped<IAuthService, AuthServiceMultiTenant>();
services.AddScoped<IUserTenantRepository, UserTenantRepository>();
```

## Benefícios

1. ✅ Mesmo email com senhas diferentes por tenant
2. ✅ Isolamento completo entre tenants
3. ✅ Admin global sem vínculo com tenant
4. ✅ Usuário pode ter diferentes roles em diferentes tenants
5. ✅ Histórico de último login por tenant
6. ✅ Controle de ativo/inativo por contexto

## Próximos Passos

- [ ] Implementar ChangePassword por tenant
- [ ] Implementar ForgotPassword/ResetPassword considerando tenant
- [ ] Criar endpoints para listar tenants de um usuário
- [ ] Criar endpoint para trocar de tenant (switch tenant)
- [ ] Implementar revogação de acesso a tenant específico
