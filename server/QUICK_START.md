# 🚀 Guia Rápido de Início

## ⚡ 3 Passos para Ativar o Sistema Multi-Tenant

### 1️⃣ Criar e Aplicar Migration (2 minutos)

```powershell
cd src\MarketMultiTenant.API
dotnet ef migrations add AddUserTenantMultiTenancy --project ..\MarketMultiTenant.Infrastructure
dotnet ef database update --project ..\MarketMultiTenant.Infrastructure
```

### 2️⃣ Atualizar Program.cs (30 segundos)

Abra `src/MarketMultiTenant.API/Program.cs` e substitua:

```csharp
// ANTES
services.AddScoped<IAuthService, AuthService>();

// DEPOIS
services.AddScoped<IAuthService, AuthServiceMultiTenant>();
services.AddScoped<IUserTenantRepository, UserTenantRepository>();
```

### 3️⃣ Executar e Testar (1 minuto)

```powershell
dotnet run
```

Acesse: http://localhost:5000/swagger

---

## 🧪 Teste Rápido

### 1. Criar Admin Global
```http
POST http://localhost:5000/api/auth/register
Content-Type: application/json

{
  "email": "admin@test.com",
  "password": "Admin@123",
  "confirmPassword": "Admin@123",
  "firstName": "Admin",
  "lastName": "Test",
  "role": "Admin"
}
```

### 2. Login como Admin
```http
POST http://localhost:5000/api/auth/login
Content-Type: application/json

{
  "email": "admin@test.com",
  "password": "Admin@123"
}
```

### 3. Obter Informações
```http
GET http://localhost:5000/api/auth/me
Authorization: Bearer {token-do-passo-2}
```

---

## 📖 Documentação Completa

- **Início Rápido**: Este arquivo
- **Detalhes Técnicos**: `MULTI_TENANT_AUTH.md`
- **Guia de Migração**: `MIGRATION_GUIDE.md`
- **Configuração**: `PROGRAM_CS_SETUP.md`
- **Testes Completos**: `MarketMultiTenant.API.MultiTenant.http`

---

## ❓ FAQ Rápido

**P: Como criar usuário em um tenant?**  
R: Use `tenantIdentifier` no registro:
```json
{
  "email": "user@test.com",
  "password": "Pass@123",
  "tenantIdentifier": "guid-do-tenant",
  "role": "Manager"
}
```

**P: Mesmo email pode ter senhas diferentes?**  
R: Sim! Cada tenant tem senha independente.

**P: Como fazer login em tenant específico?**  
R: Inclua `tenantIdentifier` no login:
```json
{
  "email": "user@test.com",
  "password": "Pass@123",
  "tenantIdentifier": "guid-do-tenant"
}
```

**P: Diferença entre Admin e AdminTenant?**  
R: 
- **Admin**: Global, sem tenant (acesso total)
- **AdminTenant**: Específico de um tenant

---

## 🎯 Próximos Passos

1. ✅ Aplicar migration
2. ✅ Atualizar Program.cs
3. ✅ Testar endpoints básicos
4. 📖 Ler documentação completa
5. 🧪 Testar cenários avançados

---

**Tudo pronto!** 🎉

Se encontrar problemas, consulte `MIGRATION_GUIDE.md` para troubleshooting.
