# 🏪 MarketMultiTenant API - Multitenancy com Identity

Sistema de API REST multitenancy com isolamento por schema no PostgreSQL e ASP.NET Core Identity, implementado com **Clean Architecture**, **SOLID** e **Clean Code**.

## 🎯 Características

- ✅ **Clean Architecture**: Separação clara de responsabilidades em camadas
- ✅ **SOLID Principles**: Código manutenível e extensível
- ✅ **Clean Code**: Código legível e bem documentado
- ✅ **Multitenancy por Schema**: Isolamento total de dados entre tenants
- ✅ **ASP.NET Core Identity**: Autenticação e autorização completas
- ✅ **JWT Bearer Authentication**: Tokens seguros para API
- ✅ **Role-Based Authorization**: Controle de acesso por roles
- ✅ **ASP.NET Core 8**: Framework moderno e performático
- ✅ **Entity Framework Core 8**: ORM com suporte a PostgreSQL
- ✅ **Repository Pattern**: Abstração de acesso a dados
- ✅ **Unit of Work**: Gerenciamento de transações
- ✅ **CQRS Pattern**: Separação de comandos e consultas
- ✅ **Domain-Driven Design**: Entidades ricas com regras de negócio

## 🏗️ Arquitetura

### Estrutura de Camadas

```
📁 SupermercadoApi/
├── 📁 Domain/                          # Camada de Domínio
│   ├── 📁 Entities/                    # Entidades do negócio
│   │   ├── BaseEntity.cs
│   │   ├── Produto.cs
│   │   ├── Cliente.cs
│   │   ├── Pedido.cs
│   │   ├── ItemPedido.cs
│   │   └── Tenant.cs
│   ├── 📁 Repositories/                # Interfaces de repositórios
│   │   ├── IRepository.cs
│   │   ├── IProdutoRepository.cs
│   │   ├── IClienteRepository.cs
│   │   ├── IPedidoRepository.cs
│   │   ├── ITenantRepository.cs
│   │   └── IUnitOfWork.cs
│   └── 📁 Enums/
│       └── StatusPedido.cs
│
├── 📁 Application/                     # Camada de Aplicação
│   ├── 📁 DTOs/                        # Data Transfer Objects
│   │   ├── ProdutoDto.cs
│   │   ├── ClienteDto.cs
│   │   ├── PedidoDto.cs
│   │   ├── TenantDto.cs
│   │   └── Common/Result.cs
│   └── 📁 Services/                    # Serviços de aplicação
│       ├── IProdutoService.cs
│       ├── ProdutoService.cs
│       ├── IClienteService.cs
│       ├── ClienteService.cs
│       ├── IPedidoService.cs
│       ├── PedidoService.cs
│       ├── ITenantService.cs
│       └── TenantService.cs
│
├── 📁 Infrastructure/                  # Camada de Infraestrutura
│   ├── 📁 Data/                        # Contextos e configurações
│   │   ├── MasterDbContext.cs
│   │   ├── TenantDbContext.cs
│   │   └── 📁 Configurations/
│   │       ├── ProdutoConfiguration.cs
│   │       ├── ClienteConfiguration.cs
│   │       ├── PedidoConfiguration.cs
│   │       └── TenantConfiguration.cs
│   ├── 📁 Repositories/                # Implementação dos repositórios
│   │   ├── Repository.cs
│   │   ├── ProdutoRepository.cs
│   │   ├── ClienteRepository.cs
│   │   ├── PedidoRepository.cs
│   │   ├── TenantRepository.cs
│   │   └── UnitOfWork.cs
│   └── 📁 Multitenancy/                # Serviços de multitenancy
│       ├── ITenantContext.cs
│       ├── TenantContext.cs
│       ├── ITenantResolver.cs
│       ├── TenantResolver.cs
│       ├── ITenantDbContextFactory.cs
│       ├── TenantDbContextFactory.cs
│       └── TenantMiddleware.cs
│
└── 📁 API/                             # Camada de Apresentação
    ├── 📁 Controllers/
    │   ├── BaseApiController.cs
    │   ├── ProdutosController.cs
    │   ├── ClientesController.cs
    │   ├── PedidosController.cs
    │   └── TenantsController.cs
    └── Program.cs
```

### Fluxo de Dados

```
┌─────────────┐
│   Cliente   │
└──────┬──────┘
       │ HTTP Request (Header: X-Tenant-Id)
       ↓
┌─────────────────────────────────┐
│      API Layer (Controllers)     │
│  - Validação de entrada          │
│  - Retorno de responses          │
└────────────┬────────────────────┘
             │
             ↓
┌─────────────────────────────────┐
│  Application Layer (Services)    │
│  - Lógica de aplicação           │
│  - Orquestração de operações     │
│  - DTOs e mapeamentos            │
└────────────┬────────────────────┘
             │
             ↓
┌─────────────────────────────────┐
│    Domain Layer (Entities)       │
│  - Regras de negócio             │
│  - Validações de domínio         │
│  - Entidades ricas               │
└────────────┬────────────────────┘
             │
             ↓
┌─────────────────────────────────┐
│ Infrastructure (Repositories)    │
│  - Acesso a dados                │
│  - Multitenancy por schema       │
│  - EF Core                       │
└────────────┬────────────────────┘
             │
             ↓
┌─────────────────────────────────┐
│       PostgreSQL Database        │
│  - Schema: public (tenants)      │
│  - Schema: sm_centro             │
│  - Schema: sm_norte              │
│  - Schema: sm_sul                │
└─────────────────────────────────┘
```

## 🔧 Princípios SOLID Aplicados

### 1. **S**ingle Responsibility Principle (SRP)
- Cada classe tem uma única responsabilidade
- Controllers apenas recebem requests e retornam responses
- Services contêm lógica de aplicação
- Repositories apenas acessam dados
- Entities contêm regras de negócio

### 2. **O**pen/Closed Principle (OCP)
- Interfaces para extensibilidade
- Classes abertas para extensão, fechadas para modificação
- Strategy pattern para resolução de tenant

### 3. **L**iskov Substitution Principle (LSP)
- Implementações de repositórios são intercambiáveis
- BaseEntity pode ser substituído por suas derivadas

### 4. **I**nterface Segregation Principle (ISP)
- Interfaces específicas (IProdutoRepository, IClienteRepository)
- Clientes não dependem de métodos que não usam

### 5. **D**ependency Inversion Principle (DIP)
- Dependências via interfaces
- Injeção de dependência em toda a aplicação
- Inversão de controle (IoC Container)

## 📦 Instalação e Configuração

### Pré-requisitos

- .NET 9 SDK
- PostgreSQL 14+
- Visual Studio 2022 / VS Code / Rider

### 1. Clonar Repositório

```bash
git clone <repository-url>
cd SupermercadoApi
```

### 2. Configurar PostgreSQL

```bash
# Criar banco de dados
createdb supermercados_db

# Ou via SQL
psql -U postgres
CREATE DATABASE supermercados_db;
\q
```

### 3. Configurar Connection String

Edite `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=supermercados_db;Username=seu_usuario;Password=sua_senha"
  }
}
```

### 4. Instalar Dependências

```bash
dotnet restore
```

### 5. Aplicar Migrations

```bash
# Migration para schema público (tenants)
dotnet ef migrations add InitialMaster \
  --context MasterDbContext \
  --output-dir Infrastructure/Data/Migrations/Master

# Migration para schemas dos tenants
dotnet ef migrations add InitialTenant \
  --context TenantDbContext \
  --output-dir Infrastructure/Data/Migrations/Tenant

# Aplicar migrations
dotnet ef database update --context MasterDbContext
```

### 6. Executar Aplicação

```bash
dotnet run
```

Aplicação disponível em: **http://localhost:8080**  
Swagger UI: **http://localhost:8080/swagger**

## 🔐 Autenticação e Autorização

A API utiliza **ASP.NET Core Identity** com **JWT Bearer Authentication** para controle de acesso.

### Usuário Admin Padrão
- **Email**: `admin@marketmultitenant.com`
- **Senha**: `Admin123!`
- **Role**: `Admin`

### Endpoints de Autenticação

#### Registrar novo usuário
```http
POST /api/auth/register
Content-Type: application/json

{
  "email": "usuario@exemplo.com",
  "password": "Senha123!",
  "confirmPassword": "Senha123!",
  "firstName": "João",
  "lastName": "Silva"
}
```

#### Fazer login
```http
POST /api/auth/login
Content-Type: application/json

{
  "email": "admin@marketmultitenant.com",
  "password": "Admin123!"
}
```

#### Usar token JWT
```http
GET /api/users
Authorization: Bearer {token-jwt}
X-Tenant-Id: supermercado-centro
```

### Roles do Sistema
- **Admin**: Acesso completo ao sistema
- **Manager**: Gerenciamento de operações
- **Employee**: Operações básicas
- **Customer**: Acesso limitado

## 🚀 Uso da API

### 1. Criar Tenant (Supermercado)

```http
POST /api/tenants
Content-Type: application/json

{
  "identificador": "supermercado-centro",
  "nome": "Supermercado Centro"
}
```

**Response:**
```json
{
  "id": 1,
  "identificador": "supermercado-centro",
  "nome": "Supermercado Centro",
  "schemaName": "sm_supermercado_centro",
  "ativo": true,
  "dataCriacao": "2025-11-06T10:00:00Z"
}
```

### 2. Criar Produto (Com Tenant)

```http
POST /api/produtos
Content-Type: application/json
X-Tenant-Id: supermercado-centro

{
  "nome": "Arroz Tipo 1",
  "descricao": "Arroz branco tipo 1 - pacote 5kg",
  "preco": 25.90,
  "estoqueAtual": 100,
  "categoria": "Alimentos"
}
```

### 3. Criar Cliente

```http
POST /api/clientes
Content-Type: application/json
X-Tenant-Id: supermercado-centro

{
  "nome": "João Silva",
  "email": "joao@email.com",
  "telefone": "(85) 98765-4321",
  "cpf": "12345678900",
  "endereco": "Rua das Flores, 123"
}
```

### 4. Criar Pedido

```http
POST /api/pedidos
Content-Type: application/json
X-Tenant-Id: supermercado-centro

{
  "clienteId": 1,
  "itens": [
    {
      "produtoId": 1,
      "quantidade": 2
    },
    {
      "produtoId": 2,
      "quantidade": 3
    }
  ]
}
```

### 5. Processar Pedido

```http
PATCH /api/pedidos/1/processar
X-Tenant-Id: supermercado-centro
```

### 6. Concluir Pedido

```http
PATCH /api/pedidos/1/concluir
X-Tenant-Id: supermercado-centro
```

## 🔐 Isolamento de Dados

### Multitenancy por Schema

Cada tenant possui seu próprio schema no PostgreSQL:

```sql
-- Schema público (gerenciamento de tenants)
public.tenants

-- Schemas isolados por tenant
sm_supermercado_centro.produtos
sm_supermercado_centro.clientes
sm_supermercado_centro.pedidos

sm_supermercado_norte.produtos
sm_supermercado_norte.clientes
sm_supermercado_norte.pedidos
```

### Vantagens

✅ **Isolamento Total**: Dados completamente separados  
✅ **Performance**: Índices e otimizações independentes  
✅ **Segurança**: Impossível acessar dados de outro tenant  
✅ **Escalabilidade**: Fácil migração de tenants para outros servidores  
✅ **Backup**: Backup seletivo por tenant

## 📖 Documentação da API

### Swagger/OpenAPI

A API está completamente documentada com **Swagger/OpenAPI** e inclui:

- ✅ **Autenticação JWT**: Interface para configurar Bearer tokens
- ✅ **Multitenancy**: Header `X-Tenant-Id` para isolamento
- ✅ **Endpoints completos**: Todos os CRUDs documentados
- ✅ **Exemplos interativos**: Teste direto na interface
- ✅ **Schemas detalhados**: DTOs e validações documentadas

**URL do Swagger**: http://localhost:8080/swagger

### Como usar o Swagger:

1. **Autenticação**: Use o endpoint `/api/auth/login` para obter um token
2. **Configurar JWT**: Clique no botão "Authorize" e insira `Bearer {token}`
3. **Configurar Tenant**: Adicione o header `X-Tenant-Id` com o identificador do tenant
4. **Testar endpoints**: Todos os endpoints estão disponíveis para teste interativo

## 🧪 Testando Isolamento

```bash
# Criar produto no Supermercado Centro
curl -X POST http://localhost:8080/api/produtos \
  -H "Content-Type: application/json" \
  -H "X-Tenant-Id: supermercado-centro" \
  -d '{"nome":"Arroz","preco":25.90,"estoqueAtual":100,"categoria":"Alimentos"}'

# Listar produtos do Supermercado Norte (NÃO verá o produto acima)
curl http://localhost:8080/api/produtos \
  -H "X-Tenant-Id: supermercado-norte"
```

## 📊 Modelo de Dados

### Entidades

- **Tenant**: Representa um supermercado (schema público)
- **Produto**: Produtos disponíveis no supermercado
- **Cliente**: Clientes cadastrados
- **Pedido**: Pedidos realizados
- **ItemPedido**: Itens de um pedido

### Relacionamentos

```
Cliente 1──→ N Pedido
Pedido 1──→ N ItemPedido
ItemPedido N──→ 1 Produto
```

## 🛠️ Tecnologias

- **ASP.NET Core 8**
- **ASP.NET Core Identity**
- **JWT Bearer Authentication**
- **Entity Framework Core 8**
- **PostgreSQL 15+**
- **Npgsql**
- **Swagger/OpenAPI** (com autenticação JWT)
- **Clean Architecture**
- **SOLID Principles**

## 📚 Padrões de Projeto

- ✅ Repository Pattern
- ✅ Unit of Work
- ✅ Dependency Injection
- ✅ Factory Pattern
- ✅ Strategy Pattern (Tenant Resolution)
- ✅ CQRS (Command Query Responsibility Segregation)

## 🤝 Contribuindo

Contribuições são bem-vindas! Siga os princípios SOLID e Clean Code.

## 📄 Licença

Este projeto é livre para uso educacional e comercial.

---

**Desenvolvido com ❤️ seguindo Clean Architecture e SOLID**

## 🔮 Implementações futuras

Lista curta de melhorias e recursos planejados que podem ser adicionados para produção/escala:

- Cache de segundo nível com Redis (via EFCoreSecondLevelCacheInterceptor) para reduzir carga no banco e acelerar consultas comuns.
- Implementar um IEFCacheKeyProvider tenant-aware (ou prefixo por tenant) para evitar cross-tenant cache hits quando usar Redis.
- Estratégia de invalidação de cache por entidade/coleção (após INSERT/UPDATE/DELETE) e expiração configurável por ambiente.
- Testes automatizados de integração multi-tenant (scripts que povoam múltiplos schemas e comparam resultados entre EF e SQL cru).
- Automatizar seed determinístico por tenant para facilitar testes reprodutíveis e CI.
- Pipeline CI/CD com etapas: build, lint, testes e execução dos cenários de integração (containers Postgres + Redis no pipeline).
- Observability: métricas e tracing (Prometheus/OpenTelemetry) para monitorar latência por tenant e cache hit/miss.
- Documentação operacional: playbooks para migração de schema, backup/restore por tenant e procedimentos de failover.

Se quiser, posso implementar algum destes itens (por exemplo: provider tenant-aware para Redis + registro no `Program.cs`) como um PR.