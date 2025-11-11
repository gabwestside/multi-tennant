# MarketMultiTenant Console

Aplicação console para gerenciamento de migrations, tenants e seeds do sistema MarketMultiTenant.

## Comandos Disponíveis

### 1. Inicializar o Sistema Completo
Aplica migrations, cria tenants padrão e popula dados iniciais.

```bash
dotnet run --project MarketMultiTenant.Console init
```

### 2. Aplicar Migrations
Aplica as migrations pendentes no banco de dados master (schema público).

```bash
dotnet run --project MarketMultiTenant.Console migrate
```

### 3. Criar Tenant
Cria um novo tenant com schema dedicado, aplica migrations e popula dados iniciais.

```bash
dotnet run --project MarketMultiTenant.Console create-tenant <identificador> "<nome>"
```

**Exemplo:**
```bash
dotnet run --project MarketMultiTenant.Console create-tenant supermercado-oeste "Supermercado Oeste"
```

### 4. Popular Dados em um Tenant
Popula dados de exemplo em um tenant específico.

```bash
dotnet run --project MarketMultiTenant.Console seed <tenant-identificador>
```

**Exemplo:**
```bash
dotnet run --project MarketMultiTenant.Console seed supermercado-centro
```

### 5. Popular Dados em Todos os Tenants
Popula dados de exemplo em todos os tenants cadastrados.

```bash
dotnet run --project MarketMultiTenant.Console seed-all
```

### 6. Listar Tenants
Lista todos os tenants cadastrados no sistema.

```bash
dotnet run --project MarketMultiTenant.Console list-tenants
```

### 7. Ajuda
Exibe a lista de comandos disponíveis.

```bash
dotnet run --project MarketMultiTenant.Console help
```

## Configuração

A string de conexão pode ser configurada no arquivo `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=MarketMultiTenant;Username=postgres;Password=postgres"
  }
}
```

## Uso Recomendado

### Primeira Execução
Para configurar o sistema pela primeira vez:

```bash
# Inicializa tudo de uma vez (recomendado)
dotnet run --project MarketMultiTenant.Console init
```

### Adicionar Novo Tenant
```bash
# 1. Criar o tenant (já popula dados automaticamente)
dotnet run --project MarketMultiTenant.Console create-tenant meu-mercado "Meu Mercado"

# 2. Listar para verificar
dotnet run --project MarketMultiTenant.Console list-tenants
```

### Re-popular Dados
```bash
# Popular um tenant específico
dotnet run --project MarketMultiTenant.Console seed supermercado-centro

# Ou popular todos
dotnet run --project MarketMultiTenant.Console seed-all
```

## Tenants Padrão

O comando `init` cria automaticamente os seguintes tenants:

- **supermercado-centro** - Supermercado Centro
- **mercado-norte** - Mercado Norte
- **loja-sul** - Loja Sul

Cada tenant possui:
- Schema dedicado no PostgreSQL
- Tabelas completas (produtos, clientes, pedidos, itens_pedido)
- Dados de exemplo (8 produtos, 5 clientes)

## Estrutura de Schemas

- **Schema público (public)**: Tabela de tenants
- **Schema sm_supermercado_centro**: Dados do Supermercado Centro
- **Schema sm_mercado_norte**: Dados do Mercado Norte
- **Schema sm_loja_sul**: Dados da Loja Sul

## Notas

- O comando `create-tenant` já aplica as migrations e popula dados automaticamente
- Todos os comandos utilizam logging para acompanhamento das operações
- Em caso de erro, verifique a string de conexão e se o PostgreSQL está rodando
