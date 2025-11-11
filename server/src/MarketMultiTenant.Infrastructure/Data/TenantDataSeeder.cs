using Bogus;
using Bogus.Extensions.Brazil;
using MarketMultiTenant.Domain.Entities;
using MarketMultiTenant.Domain.Enums;
using MarketMultiTenant.Domain.Repositories;
using MarketMultiTenant.Infrastructure.Multitenancy;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging;

namespace MarketMultiTenant.Infrastructure.Data
{
    public class TenantDataSeeder
    {
        private readonly ITenantDbContextFactory _contextFactory;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ITenantRepository _tenantRepository;
        private readonly ILogger<TenantDataSeeder> _logger;

        public TenantDataSeeder(
            ITenantDbContextFactory contextFactory,
            UserManager<ApplicationUser> userManager,
            ITenantRepository tenantRepository,
            ILogger<TenantDataSeeder> logger)
        {
            _contextFactory = contextFactory;
            _userManager = userManager;
            _tenantRepository = tenantRepository;
            _logger = logger;
        }

        public async Task CreateTenantTablesIfNotExistAsync(string tenantId, CancellationToken cancellationToken)
        {
            try
            {
                var tenantContext = await _contextFactory.CreateDbContextAsync(tenantId, cancellationToken);

                var canConnect = await tenantContext.Database.CanConnectAsync(cancellationToken);

                if (!canConnect)
                {
                    _logger.LogError("Não foi possível conectar ao banco de dados para tenant {TenantId}", tenantId);
                    throw new InvalidOperationException($"Não foi possível conectar ao banco de dados para tenant {tenantId}");
                }

                var creator = (RelationalDatabaseCreator)tenantContext.Database.GetService<IDatabaseCreator>();
                await creator.CreateTablesAsync();

                _logger.LogInformation("Tabelas verificadas/criadas para tenant {TenantId}", tenantId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao fazer seed de dados para tenant {TenantId}", tenantId);
                throw;
            }
        }

        public async Task SeedAsync(string tenantId, CancellationToken cancellationToken = default)
        {
            try
            {
                var tenantContext = await _contextFactory.CreateDbContextAsync(tenantId, cancellationToken);

                // Criar schema e tabelas se não existirem
                var canConnect = await tenantContext.Database.CanConnectAsync(cancellationToken);
                if (!canConnect)
                {
                    _logger.LogError("Não foi possível conectar ao banco de dados para tenant {TenantId}", tenantId);
                    throw new InvalidOperationException($"Não foi possível conectar ao banco de dados para tenant {tenantId}");
                }

                var creator = (RelationalDatabaseCreator)tenantContext.Database.GetService<IDatabaseCreator>();
                await creator.CreateTablesAsync();

                _logger.LogInformation("Tabelas verificadas/criadas para tenant {TenantId}", tenantId);

                // Verificar se já existem dados
                var hasProducts = false;
                try
                {
                    hasProducts = await tenantContext.Produtos.AnyAsync(cancellationToken);
                }
                catch
                {
                    // Tabela ainda não existe, seguir com seed
                }

                if (hasProducts)
                {
                    _logger.LogInformation("Tenant {TenantId} já possui dados, pulando seed...", tenantId);
                    await tenantContext.DisposeAsync();
                    return;
                }

                // Seed de produtos com Bogus - IMPORTANTE: Gerar seed diferente para cada tenant
                // Usa um cálculo baseado nos caracteres do tenantId para garantir dados diferentes e reproduzíveis
                var seedValue = 0;
                foreach (var c in tenantId)
                {
                    seedValue = seedValue * 31 + c;
                }
                Randomizer.Seed = new Random(seedValue);

                var categorias = new[] { "Alimentos", "Bebidas", "Limpeza", "Higiene", "Padaria", "Laticínios", "Hortifruti", "Açougue", "Mercearia", "Congelados" };

                var produtoFaker = new Faker<Produto>("pt_BR")
                    .CustomInstantiator(f => new Produto(
                        nome: f.Commerce.ProductName(),
                        descricao: f.Commerce.ProductDescription(),
                        preco: decimal.Parse(f.Commerce.Price(0.50m, 500.00m, 2)),
                        estoqueAtual: f.Random.Int(10, 300),
                        categoria: f.PickRandom(categorias)
                    ));

                var produtos = produtoFaker.Generate(50); // Gera 50 produtos aleatórios

                // Garantir que não há entidades antigas rastreadas antes de adicionar o batch
                tenantContext.ChangeTracker.Clear();

                // Usar AddRangeAsync para adicionar todos os produtos
                // O Entity Framework deixará o banco de dados gerar automaticamente o ID via IDENTITY
                await tenantContext.Produtos.AddRangeAsync(produtos, cancellationToken);
                await tenantContext.SaveChangesAsync(cancellationToken);

                _logger.LogInformation("{Count} produtos criados para tenant {TenantId}", produtos.Count, tenantId);

                // Seed de clientes com Bogus
                var clienteFaker = new Faker<Cliente>("pt_BR")
                    .CustomInstantiator(f => new Cliente(
                        nome: f.Name.FullName(),
                        email: f.Internet.Email(),
                        telefone: f.Phone.PhoneNumber("(##) #####-####"),
                        cpf: f.Person.Cpf(false), // CPF válido sem formatação
                        endereco: f.Address.FullAddress()
                    ));

                var clientes = clienteFaker.Generate(30); // Gera 30 clientes aleatórios

                // Garantir que não há entidades antigas rastreadas antes de adicionar o batch
                tenantContext.ChangeTracker.Clear();

                // Usar AddRangeAsync para adicionar todos os clientes
                // O Entity Framework deixará o banco de dados gerar automaticamente o ID via IDENTITY
                await tenantContext.Clientes.AddRangeAsync(clientes, cancellationToken);
                await tenantContext.SaveChangesAsync(cancellationToken);

                _logger.LogInformation("{Count} clientes criados para tenant {TenantId}", clientes.Count, tenantId);

                try
                {
                    // Seed de pedidos com Bogus
                    _logger.LogInformation("Iniciando seed de pedidos para tenant {TenantId}", tenantId);
                    var pedidoFaker = new Faker<Pedido>("pt_BR")
                        .CustomInstantiator(f =>
                        {
                            var cliente = f.PickRandom(clientes);
                            return new Pedido(cliente.Id);
                        });

                    var pedidos = pedidoFaker.Generate(20); // Gera 20 pedidos aleatórios

                    // Para cada pedido, criar itens de pedido e configurar propriedades
                    var itemPedidoFaker = new Faker("pt_BR");
                    var todosItensPedido = new List<ItemPedido>();

                    foreach (var pedido in pedidos)
                    {
                        // Configurar propriedades do pedido usando reflexão
                        var faker = new Faker("pt_BR");
                        var statusProperty = typeof(Pedido).GetProperty("Status");
                        statusProperty?.SetValue(pedido, faker.PickRandom<StatusPedido>());

                        var numeroItens = faker.Random.Int(1, 5); // 1 a 5 itens por pedido
                        var itensPedido = new List<ItemPedido>();

                        for (int i = 0; i < numeroItens; i++)
                        {
                            var produto = faker.PickRandom(produtos);
                            var quantidade = faker.Random.Int(1, 10);

                            var itemPedido = new ItemPedido(
                                produtoId: produto.Id,
                                quantidade: quantidade,
                                precoUnitario: produto.Preco
                            );

                            // Não setar PedidoId diretamente; adicionar ao pedido irá configurar o relacionamento
                            itensPedido.Add(itemPedido);
                        }

                        // Adicionar itens ao pedido usando reflexão para acessar a coleção privada '_itens'
                        var itensField = typeof(Pedido).GetField("_itens", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                        var itensList = itensField?.GetValue(pedido) as List<ItemPedido>;
                        if (itensList != null)
                        {
                            // Antes de adicionar, associar a navegação 'Pedido' em cada item para que o EF entenda a relação
                            var pedidoProp = typeof(ItemPedido).GetProperty("Pedido", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                            foreach (var it in itensPedido)
                            {
                                pedidoProp?.SetValue(it, pedido);
                            }

                            itensList.AddRange(itensPedido);
                        }

                        // Recalcular valor total chamando o método privado em português
                        var recalcularMethod = typeof(Pedido).GetMethod("RecalcularValorTotal", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                        recalcularMethod?.Invoke(pedido, null);

                        todosItensPedido.AddRange(itensPedido);
                    }

                    // Garantir que não há entidades antigas rastreadas antes de adicionar o batch
                    tenantContext.ChangeTracker.Clear();

                    // Adicionar pedidos (itens serão salvos automaticamente devido ao cascade)
                    await tenantContext.Pedidos.AddRangeAsync(pedidos, cancellationToken);
                    await tenantContext.SaveChangesAsync(cancellationToken);

                    _logger.LogInformation("{Count} pedidos criados para tenant {TenantId}", pedidos.Count, tenantId);

                    _logger.LogInformation("{Count} itens de pedido criados para tenant {TenantId}", todosItensPedido.Count, tenantId);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Erro ao criar pedidos para tenant {TenantId}", tenantId);
                    // Continuar sem pedidos por enquanto
                }
                finally
                {
                    await tenantContext.DisposeAsync();
                    _logger.LogInformation("Seed de dados concluído para tenant {TenantId}", tenantId);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao fazer seed de dados para tenant {TenantId}", tenantId);
                throw;
            }
        }

        public async Task SeedUsersAsync(string tenantId, CancellationToken cancellationToken = default)
        {
            // Este método foi movido para UserSeeder
            // Use DatabaseSeeder.SeedUsersForTenantAsync em vez disso
            await Task.CompletedTask;
            throw new NotSupportedException("Este método foi movido para UserSeeder. Use DatabaseSeeder.SeedUsersForTenantAsync.");
        }
    }
}
