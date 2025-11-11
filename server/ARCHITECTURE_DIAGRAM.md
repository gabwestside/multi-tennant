# Diagrama de Relacionamento - Sistema Multi-Tenant

```
┌─────────────────────────────────────────────────────────────────────┐
│                      MODELO DE DADOS                                 │
└─────────────────────────────────────────────────────────────────────┘

┌──────────────────────┐
│  ApplicationUser     │  (Tabela Identity: AspNetUsers)
├──────────────────────┤
│ Id (PK)              │  ─┐
│ Identifier (GUID)    │   │
│ Email (único)        │   │
│ UserName             │   │
│ FirstName            │   │
│ LastName             │   │
│ IsActive             │   │
│ CreatedAt            │   │
└──────────────────────┘   │
                           │ 1
                           │
                           │
                           │ N
                     ┌─────▼──────────────┐
                     │   UserTenant       │  (Nova tabela)
                     ├────────────────────┤
                     │ Id (PK)            │
                     │ Identifier (GUID)  │
                     │ ApplicationUserId  │  (FK → ApplicationUser)
                     │ TenantId           │  (FK → Tenant, nullable)
                     │ PasswordHash       │  ← Senha específica do tenant
                     │ Role               │  ← Role específica do tenant
                     │ IsActive           │
                     │ CreatedAt          │
                     │ UpdatedAt          │
                     │ LastLoginAt        │
                     └────────────────────┘
                           │ N
                           │
                           │ 1
                     ┌─────▼──────────────┐
                     │   Tenant           │
                     ├────────────────────┤
                     │ Id (PK)            │
                     │ Identificador      │
                     │ Nome               │
                     │ SchemaName         │
                     │ Ativo              │
                     └────────────────────┘


┌─────────────────────────────────────────────────────────────────────┐
│                      EXEMPLOS DE USO                                 │
└─────────────────────────────────────────────────────────────────────┘

USUÁRIO: joao@email.com
├── Admin Global
│   └── UserTenant { TenantId: NULL, PasswordHash: hash("admin123"), Role: "Admin" }
│
├── Tenant A (Loja Virtual)
│   └── UserTenant { TenantId: 1, PasswordHash: hash("lojaA456"), Role: "AdminTenant" }
│
└── Tenant B (Delivery)
    └── UserTenant { TenantId: 2, PasswordHash: hash("deliveryB789"), Role: "Manager" }


USUÁRIO: maria@email.com
├── Tenant A (Loja Virtual)
│   └── UserTenant { TenantId: 1, PasswordHash: hash("maria123"), Role: "Employee" }
│
└── Tenant C (Marketplace)
    └── UserTenant { TenantId: 3, PasswordHash: hash("maria456"), Role: "Customer" }


┌─────────────────────────────────────────────────────────────────────┐
│                   FLUXO DE AUTENTICAÇÃO                              │
└─────────────────────────────────────────────────────────────────────┘

CENÁRIO 1: Login como Admin Global
─────────────────────────────────────
1. POST /api/auth/login
   Body: { email: "joao@email.com", password: "admin123" }
   
2. Sistema busca ApplicationUser por email
3. Sistema busca UserTenant WHERE ApplicationUserId = X AND TenantId IS NULL
4. Sistema verifica password contra UserTenant.PasswordHash
5. Retorna JWT com claims:
   - sub: user-identifier
   - email: joao@email.com
   - role: Admin
   (sem tenantId)


CENÁRIO 2: Login no Tenant A
─────────────────────────────
1. POST /api/auth/login
   Body: { 
     email: "joao@email.com", 
     password: "lojaA456",
     tenantIdentifier: "guid-tenant-a"
   }
   
2. Sistema busca ApplicationUser por email
3. Sistema busca Tenant por identificador
4. Sistema busca UserTenant WHERE ApplicationUserId = X AND TenantId = 1
5. Sistema verifica password contra UserTenant.PasswordHash (diferente do Admin!)
6. Retorna JWT com claims:
   - sub: user-identifier
   - email: joao@email.com
   - role: AdminTenant
   - tenantId: guid-tenant-a
   - tenantName: Loja Virtual


┌─────────────────────────────────────────────────────────────────────┐
│                   REGRAS DE NEGÓCIO                                  │
└─────────────────────────────────────────────────────────────────────┘

✓ Um ApplicationUser pode ter múltiplos UserTenants
✓ Cada UserTenant tem sua própria senha
✓ Cada UserTenant tem sua própria role
✓ Admin é SEMPRE global (TenantId = NULL)
✓ AdminTenant, Manager, Employee, Customer são sempre específicos de tenant
✓ Não pode existir dois UserTenants com mesmo (ApplicationUserId, TenantId)
  ← Garantido por índice único

✗ Admin NÃO PODE ter TenantId
✗ Roles não-Admin DEVEM ter TenantId
✗ Mesmo email não pode ter duas senhas para o MESMO tenant


┌─────────────────────────────────────────────────────────────────────┐
│                   ROLES E HIERARQUIA                                 │
└─────────────────────────────────────────────────────────────────────┘

Admin (Global)
├─ Acesso a todos os recursos
├─ Gerencia tenants
├─ Não vinculado a nenhum tenant específico
└─ TenantId = NULL

AdminTenant (Tenant-specific)
├─ Acesso total DENTRO do tenant
├─ Gerencia usuários do tenant
├─ Gerencia configurações do tenant
└─ TenantId = ID do tenant

Manager (Tenant-specific)
├─ Permissões administrativas limitadas
├─ Gerencia operações do dia-a-dia
└─ TenantId = ID do tenant

Employee (Tenant-specific)
├─ Acesso básico ao sistema
├─ Executa operações padrão
└─ TenantId = ID do tenant

Customer (Tenant-specific)
├─ Acesso limitado
├─ Visualiza apenas seus próprios dados
└─ TenantId = ID do tenant


┌─────────────────────────────────────────────────────────────────────┐
│                   SEGURANÇA                                          │
└─────────────────────────────────────────────────────────────────────┘

1. ISOLAMENTO DE SENHAS
   ─────────────────────
   ✓ Cada UserTenant tem seu próprio PasswordHash
   ✓ Senha do Tenant A não funciona no Tenant B
   ✓ Comprometimento de uma senha não afeta outras

2. ISOLAMENTO DE DADOS
   ────────────────────
   ✓ Token JWT contém tenantId
   ✓ Middleware valida acesso aos dados do tenant
   ✓ Queries filtram por tenant automaticamente

3. CONTROLE DE ACESSO
   ───────────────────
   ✓ Role específica por tenant
   ✓ Admin global bypass tenant checks
   ✓ UserTenant.IsActive permite desativar acesso específico

4. AUDITORIA
   ──────────
   ✓ LastLoginAt por UserTenant
   ✓ CreatedAt/UpdatedAt para rastreabilidade
   ✓ Histórico independente por contexto
