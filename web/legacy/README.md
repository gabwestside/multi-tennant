# Sistema de Supermercado - MultiTenant

Sistema de gerenciamento para supermercados com suporte a múltiplos tenants (multi-inquilino).

## 📁 Estrutura de Arquivos

```
supermarket-system/
│
├── index.html                 # Página principal do sistema
│
├── css/
│   ├── variables.css         # Variáveis CSS (cores, fontes, etc)
│   └── styles.css            # Estilos customizados da aplicação
│
├── js/
│   ├── config.js             # Configurações da API
│   ├── api.js                # Funções para chamadas à API
│   ├── utils.js              # Funções utilitárias (formatação, paginação)
│   ├── auth.js               # Gerenciamento de autenticação
│   ├── tenants.js            # Gerenciamento de tenants
│   ├── produtos.js           # CRUD de produtos
│   ├── clientes.js           # CRUD de clientes
│   ├── pedidos.js            # CRUD de pedidos
│   ├── usuarios.js           # CRUD de usuários
│   ├── navigation.js         # Navegação entre seções
│   └── main.js               # Inicialização e event handlers
│
└── README.md                 # Este arquivo
```

## 🚀 Como Usar

### 1. Configuração Inicial

Edite o arquivo `js/config.js` e altere a URL da API:

```javascript
const API_BASE_URL = 'https://localhost:7196'; // Altere para sua URL
```

### 2. Estrutura de Diretórios

Certifique-se de que todos os arquivos estão na estrutura correta:

- Coloque `index.html` na raiz
- Crie as pastas `css/` e `js/`
- Coloque cada arquivo CSS na pasta `css/`
- Coloque cada arquivo JS na pasta `js/`

### 3. Executando a Aplicação

#### Opção 1: Servidor Local (Recomendado)

Use um servidor HTTP local. Exemplos:

**Python 3:**
```bash
python -m http.server 8000
```

**Node.js (http-server):**
```bash
npx http-server -p 8000
```

**PHP:**
```bash
php -S localhost:8000
```

Depois acesse: `http://localhost:8000`

#### Opção 2: Abrir Diretamente

Você pode abrir o `index.html` diretamente no navegador, mas algumas funcionalidades podem ter restrições de CORS.

### 4. API Backend

Certifique-se de que sua API backend está rodando e configurada corretamente:

- A API deve estar acessível na URL configurada
- Configure o CORS para aceitar requisições do frontend
- Verifique se todos os endpoints estão funcionando

## 📋 Funcionalidades

### Autenticação
- ✅ Login com email/senha
- ✅ Registro de novos usuários
- ✅ Seleção de tenant no login
- ✅ Lembar-me (persistência de sessão)
- ✅ Logout

### Dashboard
- ✅ Visão geral com estatísticas
- ✅ Total de produtos, clientes, pedidos e tenants

### Gestão de Produtos
- ✅ Listar produtos com paginação
- ✅ Criar novo produto
- ✅ Editar produto existente
- ✅ Excluir produto
- ✅ Busca por nome/descrição
- ✅ Filtro por tenant

### Gestão de Clientes
- ✅ Listar clientes com paginação
- ✅ Criar novo cliente
- ✅ Editar cliente existente
- ✅ Visualizar detalhes e histórico de pedidos
- ✅ Excluir cliente
- ✅ Busca por nome/email/CPF
- ✅ Máscaras para CPF e telefone

### Gestão de Pedidos
- ✅ Listar pedidos com paginação
- ✅ Criar novo pedido (múltiplos produtos)
- ✅ Visualizar detalhes do pedido
- ✅ Status do pedido (Pendente, Processando, Concluído, Cancelado)
- ✅ Cálculo automático de totais

### Gestão de Tenants
- ✅ Listar tenants
- ✅ Criar novo tenant
- ✅ Ativar/Desativar tenant
- ✅ Filtro de tenants ativos

### Gestão de Usuários
- ✅ Listar usuários com paginação
- ✅ Criar novo usuário
- ✅ Ativar/Desativar usuário
- ✅ Excluir usuário
- ✅ Associação com tenant

## 🎨 Recursos da Interface

- **Design Moderno**: Interface limpa com gradientes e animações
- **Responsivo**: Funciona em desktop, tablet e mobile
- **Dark Sidebar**: Menu lateral escuro com ícones
- **Cards Interativos**: Hover effects e transições suaves
- **Modais**: Formulários em modais do Bootstrap
- **Alertas**: Notificações de sucesso/erro
- **Paginação**: Controle completo de paginação
- **Loading**: Indicadores de carregamento
- **Máscaras**: Formatação automática de CPF e telefone

## 🔧 Tecnologias Utilizadas

- **HTML5**: Estrutura da página
- **CSS3**: Estilos e animações
- **Bootstrap 5.3.2**: Framework CSS
- **Bootstrap Icons**: Ícones
- **jQuery 3.7.1**: Manipulação do DOM
- **JavaScript ES6+**: Lógica da aplicação
- **Fetch API**: Requisições HTTP

## 📝 Estrutura de Código

### Separação por Responsabilidade

Cada arquivo JavaScript tem uma responsabilidade específica:

- **config.js**: Apenas configurações e estado global
- **api.js**: Lógica de comunicação com a API
- **utils.js**: Funções reutilizáveis
- **auth.js**: Lógica de autenticação
- **[entidade].js**: CRUD específico de cada entidade
- **navigation.js**: Controle de navegação
- **main.js**: Inicialização e bind de eventos

### Convenções de Nomenclatura

- **Funções**: camelCase (ex: `loadProdutos`)
- **Constantes**: UPPER_SNAKE_CASE (ex: `API_BASE_URL`)
- **Variáveis globais**: camelCase (ex: `authToken`)
- **IDs HTML**: camelCase (ex: `produtoNome`)
- **Classes CSS**: kebab-case (ex: `stats-card`)

## 🐛 Troubleshooting

### Erro de CORS
Se você receber erros de CORS, configure o backend para aceitar requisições do frontend ou use um servidor local.

### Dados não aparecem
1. Verifique se a API está rodando
2. Verifique a URL no `config.js`
3. Abra o console do navegador (F12) para ver erros
4. Certifique-se de que selecionou um tenant (para produtos/clientes/pedidos)

### Token expirado
Se o token expirar, faça logout e login novamente.

### Estilos não carregam
Verifique se os arquivos CSS estão na pasta `css/` e se os caminhos no HTML estão corretos.

## 🔐 Segurança

- ✅ Token JWT para autenticação
- ✅ Headers de autorização em todas as requisições
- ✅ Logout limpa todo o armazenamento local
- ✅ Validação de formulários
- ✅ Tenant isolation (multi-tenancy)

## 📱 Compatibilidade

- ✅ Chrome (recomendado)
- ✅ Firefox
- ✅ Edge
- ✅ Safari
- ⚠️ Internet Explorer (não suportado)

## 🤝 Contribuindo

Para contribuir com melhorias:

1. Mantenha a separação de responsabilidades
2. Documente funções complexas
3. Siga as convenções de nomenclatura
4. Teste em diferentes navegadores
5. Mantenha a consistência visual

## 📄 Licença

Este projeto é fornecido como está, para fins educacionais e comerciais.

## 📞 Suporte

Para dúvidas ou problemas:
- Verifique o console do navegador (F12)
- Revise a configuração da API
- Consulte a documentação da API backend

---

**Desenvolvido com ❤️ para gestão eficiente de supermercados**