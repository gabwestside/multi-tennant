# Seeders

Esta pasta contém as classes responsáveis pelo seeding (popular) de dados no sistema multi-tenant.

## Estrutura

### BaseSeeder
Classe base abstrata que fornece funcionalidades comuns para todos os seeders, como:
- Geração de valores de seed baseados no identificador do tenant para garantir dados reproduzíveis
- Logging padronizado

### RoleSeeder
Responsável por:
- Criar roles padrão do sistema (Admin, Manager, Employee, Customer)
- Criar usuário administrador padrão
- Verificar se roles já existem antes de tentar criar

### UserSeeder
Responsável por:
- Criar usuários de teste para tenants específicos
- Gerar dados aleatórios usando Bogus
- Atribuir roles aleatórias aos usuários
- Suporte para seeding em um tenant específico ou todos os tenants

### DatabaseSeeder
Coordenador principal que:
- Orquestra todas as operações de seeding
- Fornece interface unificada para operações de seeding
- Gerencia dependências entre diferentes tipos de seeding

## Uso

### Injeção de Dependência
```csharp
services.AddScoped<RoleSeeder>();
services.AddScoped<UserSeeder>();
services.AddScoped<DatabaseSeeder>();
```

### Exemplos de Uso

```csharp
// Inicializar roles
await databaseSeeder.InitializeRolesAsync();

// Criar usuários para um tenant específico
await databaseSeeder.SeedUsersForTenantAsync("tenant-id", 10);

// Criar usuários para todos os tenants
await databaseSeeder.SeedUsersForAllTenantsAsync(10);

// Seed de dados do tenant (produtos, clientes, etc.)
await databaseSeeder.SeedTenantDataAsync("tenant-id");
```

## Funcionalidades

- **Dados Reproduzíveis**: Cada tenant tem dados diferentes mas consistentes baseados no seu identificador
- **Verificação de Duplicatas**: Evita criar usuários/roles que já existem
- **Logging Detalhado**: Todas as operações são logadas para facilitar debugging
- **Configuração Flexível**: Número de usuários pode ser configurado por chamada
- **Separação de Responsabilidades**: Cada seeder tem uma responsabilidade específica

## Comandos Disponíveis no Console

- `seed-users <tenant-id>` - Popula usuários em um tenant específico
- `seed-users-all` - Popula usuários em todos os tenants
- `init` - Inicializa roles e dados básicos do sistema