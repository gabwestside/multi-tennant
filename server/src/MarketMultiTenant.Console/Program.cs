using MarketMultiTenant.Application.DTOs;
using MarketMultiTenant.Application.Services;
using MarketMultiTenant.Domain.Entities;
using MarketMultiTenant.Domain.Repositories;
using MarketMultiTenant.Infrastructure.Data;
using MarketMultiTenant.Infrastructure.Data.Seeders;
using MarketMultiTenant.Infrastructure.Multitenancy;
using MarketMultiTenant.Infrastructure.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace MarketMultiTenant.Console;

public class Program
{
    public static async Task Main(string[] args)
    {
        var host = CreateHostBuilder(args).Build();

        using var scope = host.Services.CreateScope();
        var services = scope.ServiceProvider;
        var logger = services.GetRequiredService<ILogger<Program>>();

        try
        {
            logger.LogInformation("=== Iniciando MarketMultiTenant Console ===");

            if (args.Length == 0)
            {
                await RunInteractiveMode(services, logger);
                return;
            }

            var command = args[0].ToLower();

            switch (command)
            {
                case "migrate":
                    await MigrateDatabaseAsync(services, logger);
                    break;

                //case "add-usertenant-table":
                //    await AddUserTenantTableAsync(services, logger);
                //    break;

                case "create-tenant":
                    if (args.Length < 3)
                    {
                        logger.LogError("Uso: create-tenant <identificador> <nome>");
                        return;
                    }
                    await CreateTenantAsync(services, logger, args[1], args[2]);
                    break;

                case "seed":
                    if (args.Length < 2)
                    {
                        logger.LogError("Uso: seed <tenant-identificador>");
                        return;
                    }
                    await SeedTenantAsync(services, logger, args[1]);
                    break;

                case "seed-all":
                    await SeedAllTenantsAsync(services, logger);
                    break;

                case "list-tenants":
                    await ListTenantsAsync(services, logger);
                    break;

                case "init":
                    await InitializeSystemAsync(services, logger);
                    break;

                case "clean":
                    if (args.Length < 2)
                    {
                        logger.LogError("Uso: clean <tenant-identificador>");
                        return;
                    }
                    await CleanTenantAsync(services, logger, args[1]);
                    break;

                case "clean-all":
                    await CleanAllTenantsAsync(services, logger);
                    break;

                case "check":
                    await CheckTenantsDataAsync(services, logger);
                    break;

                case "compare":
                    await CompareEFvsSqlAsync(services, logger);
                    break;

                case "test-ef-insert":
                    if (args.Length < 2)
                    {
                        logger.LogError("Uso: test-ef-insert <tenant-identificador>");
                        return;
                    }
                    await TestEFInsertAsync(services, logger, args[1]);
                    break;

                case "seed-users":
                    if (args.Length < 2)
                    {
                        logger.LogError("Uso: seed-users <tenant-identificador>");
                        return;
                    }
                    await SeedUsersTenantAsync(services, logger, args[1]);
                    break;

                case "seed-users-all":
                    await SeedUsersAllTenantsAsync(services, logger);
                    break;

                case "help":
                    ShowHelp();
                    break;

                default:
                    logger.LogError("Comando desconhecido: {Command}", command);
                    ShowHelp();
                    break;
            }

            logger.LogInformation("=== Operação concluída com sucesso ===");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Erro durante a execução");
            Environment.Exit(1);
        }
    }

    private static async Task RunInteractiveMode(IServiceProvider services, ILogger logger)
    {
        while (true)
        {
            ShowInteractiveMenu();
            var input = System.Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(input)) continue;
            if (input.ToLower() == "exit" || input == "0") break;

            try
            {
                switch (input)
                {
                    case "1":
                        await MigrateDatabaseAsync(services, logger);
                        break;

                    case "2":
                        System.Console.Write("Digite o identificador do tenant: ");
                        var id = System.Console.ReadLine()?.Trim();
                        System.Console.Write("Digite o nome do tenant: ");
                        var nome = System.Console.ReadLine()?.Trim();
                        if (!string.IsNullOrEmpty(id) && !string.IsNullOrEmpty(nome))
                            await CreateTenantAsync(services, logger, id, nome);
                        else
                            System.Console.WriteLine("Identificador e nome são obrigatórios.");
                        break;

                    case "3":
                        System.Console.Write("Digite o identificador do tenant: ");
                        var tenantId = System.Console.ReadLine()?.Trim();
                        if (!string.IsNullOrEmpty(tenantId))
                            await SeedTenantAsync(services, logger, tenantId);
                        else
                            System.Console.WriteLine("Identificador do tenant é obrigatório.");
                        break;

                    case "4":
                        await SeedAllTenantsAsync(services, logger);
                        break;

                    case "5":
                        await ListTenantsAsync(services, logger);
                        break;

                    case "6":
                        await InitializeSystemAsync(services, logger);
                        break;

                    case "7":
                        System.Console.Write("Digite o identificador do tenant: ");
                        var cleanTenantId = System.Console.ReadLine()?.Trim();
                        if (!string.IsNullOrEmpty(cleanTenantId))
                            await CleanTenantAsync(services, logger, cleanTenantId);
                        else
                            System.Console.WriteLine("Identificador do tenant é obrigatório.");
                        break;

                    case "8":
                        await CleanAllTenantsAsync(services, logger);
                        break;

                    case "9":
                        await CheckTenantsDataAsync(services, logger);
                        break;

                    case "10":
                        await CompareEFvsSqlAsync(services, logger);
                        break;

                    case "11":
                        System.Console.Write("Digite o identificador do tenant: ");
                        var testTenantId = System.Console.ReadLine()?.Trim();
                        if (!string.IsNullOrEmpty(testTenantId))
                            await TestEFInsertAsync(services, logger, testTenantId);
                        else
                            System.Console.WriteLine("Identificador do tenant é obrigatório.");
                        break;

                    case "12":
                        System.Console.Write("Digite o identificador do tenant: ");
                        var seedUsersTenantId = System.Console.ReadLine()?.Trim();
                        if (!string.IsNullOrEmpty(seedUsersTenantId))
                            await SeedUsersTenantAsync(services, logger, seedUsersTenantId);
                        else
                            System.Console.WriteLine("Identificador do tenant é obrigatório.");
                        break;

                    case "13":
                        await SeedUsersAllTenantsAsync(services, logger);
                        break;

                    default:
                        System.Console.WriteLine("Opção inválida.");
                        break;
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Erro durante a execução da operação");
                System.Console.WriteLine($"Erro: {ex.Message}");
            }

            System.Console.WriteLine("\nPressione Enter para continuar ou digite 'exit' para sair...");
            var cont = System.Console.ReadLine()?.Trim().ToLower();
            if (cont == "exit") break;
        }
    }

    private static void ShowInteractiveMenu()
    {
        System.Console.WriteLine("\n=== MarketMultiTenant Console - Menu Interativo ===\n");
        System.Console.WriteLine("1. Aplicar migrations no banco master");
        System.Console.WriteLine("2. Criar um novo tenant");
        System.Console.WriteLine("3. Popular dados em um tenant específico");
        System.Console.WriteLine("4. Popular dados em todos os tenants");
        System.Console.WriteLine("5. Listar todos os tenants");
        System.Console.WriteLine("6. Inicializar o sistema completo");
        System.Console.WriteLine("7. Limpar dados de um tenant");
        System.Console.WriteLine("8. Limpar dados de todos os tenants");
        System.Console.WriteLine("9. Verificar dados nos tenants");
        System.Console.WriteLine("10. Comparar EF Core vs SQL Puro");
        System.Console.WriteLine("11. Testar inserção com EF Core (valida autoincrement)");
        System.Console.WriteLine("12. Popular usuários em um tenant específico");
        System.Console.WriteLine("13. Popular usuários em todos os tenants");
        System.Console.WriteLine("0. Sair");
        System.Console.Write("\nEscolha uma opção: ");
    }

    private static IHostBuilder CreateHostBuilder(string[] args) =>
        Host.CreateDefaultBuilder(args)
            .ConfigureServices((context, services) =>
            {
                var connectionString = context.Configuration.GetConnectionString("DefaultConnection");

                // Database - PostgreSQL
                services.AddDbContext<MasterDbContext>(options =>
                    options.UseNpgsql(connectionString));

                // Identity Configuration
                services.AddIdentity<ApplicationUser, ApplicationRole>(options =>
                {
                    // Password settings
                    options.Password.RequireDigit = true;
                    options.Password.RequiredLength = 8;
                    options.Password.RequireNonAlphanumeric = false;
                    options.Password.RequireUppercase = true;
                    options.Password.RequireLowercase = true;

                    // Lockout settings
                    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
                    options.Lockout.MaxFailedAccessAttempts = 5;
                    options.Lockout.AllowedForNewUsers = true;

                    // User settings
                    options.User.RequireUniqueEmail = true;
                    options.User.AllowedUserNameCharacters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+";

                    // Sign in settings
                    options.SignIn.RequireConfirmedEmail = false;
                    options.SignIn.RequireConfirmedAccount = false;
                })
                .AddEntityFrameworkStores<MasterDbContext>()
                .AddDefaultTokenProviders();

                // TenantDbContext Factory
                services.AddScoped<ITenantDbContextFactory, TenantDbContextFactory>();

                // Multitenancy
                services.AddScoped<ITenantContext, TenantContext>();
                services.AddScoped<ITenantResolver, TenantResolver>();

                // Repositories
                services.AddScoped<ITenantRepository, TenantRepository>();
                services.AddScoped<IUserTenantRepository, UserTenantRepository>();

                // Data Seeder
                services.AddScoped<TenantDataSeeder>();

                // Seeders
                services.AddScoped<RoleSeeder>();
                services.AddScoped<UserSeeder>();
                services.AddScoped<DatabaseSeeder>();

                // Services
                services.AddScoped<ITenantService, TenantService>();
            });

    private static void ShowHelp()
    {
        System.Console.WriteLine("\n=== MarketMultiTenant Console - Comandos Disponíveis ===\n");
        System.Console.WriteLine("migrate                           - Aplica migrations no banco master");
        System.Console.WriteLine("create-tenant <id> <nome>         - Cria um novo tenant");
        System.Console.WriteLine("seed <tenant-id>                  - Popula dados em um tenant específico");
        System.Console.WriteLine("seed-all                          - Popula dados em todos os tenants");
        System.Console.WriteLine("seed-users <tenant-id>            - Popula usuários em um tenant específico");
        System.Console.WriteLine("seed-users-all                    - Popula usuários em todos os tenants");
        System.Console.WriteLine("list-tenants                      - Lista todos os tenants");
        System.Console.WriteLine("clean <tenant-id>                 - Remove todas as tabelas de um tenant");
        System.Console.WriteLine("clean-all                         - Remove todas as tabelas de todos os tenants");
        System.Console.WriteLine("check                             - Verifica quantos produtos/clientes existem em cada tenant");
        System.Console.WriteLine("compare                           - Compara resultados de EF Core vs SQL Puro");
        System.Console.WriteLine("init                              - Inicializa o sistema (migrate + tenants padrão + seed)");
        System.Console.WriteLine("help                              - Mostra esta ajuda");
        System.Console.WriteLine("\nExemplos:");
        System.Console.WriteLine("  dotnet run migrate");
        System.Console.WriteLine("  dotnet run create-tenant supermercado-centro \"Supermercado Centro\"");
        System.Console.WriteLine("  dotnet run clean supermercado-centro");
        System.Console.WriteLine("  dotnet run seed supermercado-centro");
        System.Console.WriteLine("  dotnet run seed-users supermercado-centro");
        System.Console.WriteLine("  dotnet run init");
        System.Console.WriteLine();
    }

    private static async Task AddUserTenantTableAsync(IServiceProvider services, ILogger logger)
    {
        logger.LogInformation("Criando tabela user_tenants no banco master...");

        var masterContext = services.GetRequiredService<MasterDbContext>();

        var sql = @"
CREATE TABLE IF NOT EXISTS public.""user_tenants"" (
    ""id"" bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    ""identifier"" uuid NOT NULL DEFAULT gen_random_uuid(),
    ""application_user_id"" bigint NOT NULL,
    ""tenant_id"" bigint NULL,
    ""password_hash"" character varying(500) NOT NULL,
    ""role"" character varying(50) NOT NULL DEFAULT 'Customer',
    ""created_at"" timestamp with time zone NOT NULL DEFAULT NOW(),
    ""updated_at"" timestamp with time zone NULL,
    ""is_active"" boolean NOT NULL DEFAULT true,
    ""last_login_at"" timestamp with time zone NULL,
    CONSTRAINT ""FK_user_tenants_AspNetUsers_application_user_id"" FOREIGN KEY (""application_user_id"") 
        REFERENCES public.""AspNetUsers""(""Id"") ON DELETE CASCADE,
    CONSTRAINT ""FK_user_tenants_tenants_tenant_id"" FOREIGN KEY (""tenant_id"") 
        REFERENCES public.""tenants""(""id"") ON DELETE CASCADE
);

CREATE UNIQUE INDEX IF NOT EXISTS ""ix_user_tenants_identifier"" ON public.""user_tenants""(""identifier"");
CREATE INDEX IF NOT EXISTS ""ix_user_tenants_role"" ON public.""user_tenants""(""role"");
CREATE INDEX IF NOT EXISTS ""ix_user_tenants_tenant_id"" ON public.""user_tenants""(""tenant_id"");
CREATE UNIQUE INDEX IF NOT EXISTS ""ix_user_tenants_user_tenant"" ON public.""user_tenants""(""application_user_id"", ""tenant_id"");

INSERT INTO ""__EFMigrationsHistory"" (""MigrationId"", ""ProductVersion"")
VALUES ('20251108134637_InitialMasterDb', '8.0.0')
ON CONFLICT DO NOTHING;";

        await masterContext.Database.ExecuteSqlRawAsync(sql);
        logger.LogInformation("✅ Tabela user_tenants criada com sucesso!");
        logger.LogInformation("✅ Migration marcada como aplicada!");
    }

    private static async Task MigrateDatabaseAsync(IServiceProvider services, ILogger logger)
    {
        logger.LogInformation("Aplicando migrations no banco master...");

        var masterContext = services.GetRequiredService<MasterDbContext>();

        await masterContext.Database.EnsureCreatedAsync();
        logger.LogInformation("Banco de dados verificado/criado.");

        var pendingMigrations = await masterContext.Database.GetPendingMigrationsAsync();
        if (pendingMigrations.Any())
        {
            logger.LogInformation("Aplicando {Count} migrations pendentes...", pendingMigrations.Count());
            await masterContext.Database.MigrateAsync();
            logger.LogInformation("Migrations aplicadas com sucesso!");
        }
        else
        {
            logger.LogInformation("Nenhuma migration pendente.");
        }
    }

    private static async Task CreateTenantAsync(IServiceProvider services, ILogger logger, string identificador, string nome)
    {
        logger.LogInformation("Criando tenant: {Identificador} - {Nome}", identificador, nome);

        var tenantService = services.GetRequiredService<ITenantService>();

        var result = await tenantService.CreateAsync(new CriarTenantRequest(identificador, nome));

        if (result.Success)
        {
            logger.LogInformation("Tenant criado com sucesso!");
            logger.LogInformation("ID: {Id}", result.Data!.Id);
            logger.LogInformation("Identificador: {Identificador}", result.Data.TenantIdentifier);
            logger.LogInformation("Schema: {Schema}", result.Data.SchemaName);
        }
        else
        {
            logger.LogError("Erro ao criar tenant: {Error}", result.ErrorMessage);
            throw new Exception(result.ErrorMessage);
        }
    }

    private static async Task SeedTenantAsync(IServiceProvider services, ILogger logger, string tenantId)
    {
        logger.LogInformation("Populando dados no tenant: {TenantId}", tenantId);

        var seeder = services.GetRequiredService<TenantDataSeeder>();
        await seeder.SeedAsync(tenantId);

        logger.LogInformation("Dados populados com sucesso!");
    }

    private static async Task SeedAllTenantsAsync(IServiceProvider services, ILogger logger)
    {
        logger.LogInformation("Populando dados em todos os tenants...");

        var tenantService = services.GetRequiredService<ITenantService>();
        var seeder = services.GetRequiredService<TenantDataSeeder>();

        var result = await tenantService.GetAllAsync();
        if (!result.Success || result.Data == null)
        {
            logger.LogError("Erro ao buscar tenants: {Error}", result.ErrorMessage);
            return;
        }

        foreach (var tenant in result.Data)
        {
            logger.LogInformation("Populando tenant: {Identificador}", tenant.TenantIdentifier);
            await seeder.SeedAsync(tenant.TenantIdentifier);
        }

        logger.LogInformation("Todos os tenants foram populados!");
    }

    private static async Task SeedUsersTenantAsync(IServiceProvider services, ILogger logger, string tenantId)
    {
        logger.LogInformation("Populando usuários no tenant: {TenantId}", tenantId);

        // Inicializar roles primeiro
        await InitializeRolesAsync(services, logger);

        var seeder = services.GetRequiredService<DatabaseSeeder>();
        await seeder.SeedUsersForTenantAsync(tenantId);

        logger.LogInformation("Usuários populados com sucesso!");
    }

    private static async Task SeedUsersAllTenantsAsync(IServiceProvider services, ILogger logger)
    {
        logger.LogInformation("Populando usuários em todos os tenants...");

        // Inicializar roles primeiro
        await InitializeRolesAsync(services, logger);

        var tenantService = services.GetRequiredService<ITenantService>();
        var seeder = services.GetRequiredService<DatabaseSeeder>();

        var result = await tenantService.GetAllAsync();
        if (!result.Success || result.Data == null)
        {
            logger.LogError("Erro ao buscar tenants: {Error}", result.ErrorMessage);
            return;
        }

        await seeder.SeedUsersForAllTenantsAsync();

        logger.LogInformation("Usuários foram populados em todos os tenants!");
    }

    private static async Task InitializeRolesAsync(IServiceProvider services, ILogger logger)
    {
        logger.LogInformation("Inicializando roles...");

        var seeder = services.GetRequiredService<DatabaseSeeder>();
        await seeder.InitializeRolesAsync();

        logger.LogInformation("Roles inicializadas com sucesso!");
    }

    private static async Task ListTenantsAsync(IServiceProvider services, ILogger logger)
    {
        logger.LogInformation("Listando tenants...\n");

        var tenantService = services.GetRequiredService<ITenantService>();
        var result = await tenantService.GetAllAsync();

        if (!result.Success || result.Data == null)
        {
            logger.LogError("Erro ao buscar tenants: {Error}", result.ErrorMessage);
            return;
        }

        System.Console.WriteLine("╔════════════════════════════════════════════════════════════════════════════╗");
        System.Console.WriteLine("║                              TENANTS CADASTRADOS                           ║");
        System.Console.WriteLine("╠════════════════════════════════════════════════════════════════════════════╣");

        foreach (var tenant in result.Data)
        {
            System.Console.WriteLine($"║ ID: {tenant.Id,-5} │ Identificador: {tenant.TenantIdentifier,-30} ║");
            System.Console.WriteLine($"║ Nome: {tenant.Nome,-65} ║");
            System.Console.WriteLine($"║ Schema: {tenant.SchemaName,-30} │ Ativo: {(tenant.Ativo ? "Sim" : "Não"),-10} ║");
            System.Console.WriteLine($"║ Criado em: {tenant.DataCriacao:dd/MM/yyyy HH:mm:ss}                                          ║");
            System.Console.WriteLine("╠════════════════════════════════════════════════════════════════════════════╣");
        }

        System.Console.WriteLine("╚════════════════════════════════════════════════════════════════════════════╝\n");
        logger.LogInformation("Total de tenants: {Count}", result.Data.Count());
    }

    private static async Task CleanTenantAsync(IServiceProvider services, ILogger logger, string tenantId)
    {
        logger.LogInformation("Limpando dados do tenant: {TenantId}", tenantId);

        var tenantService = services.GetRequiredService<ITenantService>();
        var allTenants = await tenantService.GetAllAsync();
        var tenant = allTenants.Data?.FirstOrDefault(t => t.TenantIdentifier == tenantId);

        if (tenant == null)
        {
            logger.LogError("Tenant {TenantId} não encontrado", tenantId);
            return;
        }

        var contextFactory = services.GetRequiredService<ITenantDbContextFactory>();
        var tenantContext = await contextFactory.CreateDbContextAsync(tenantId);

        var schemaName = tenantContext.SchemaName;

        // Dropar todas as tabelas do schema
        var dropTablesSql = $@"
            DROP TABLE IF EXISTS {schemaName}.itens_pedido CASCADE;
            DROP TABLE IF EXISTS {schemaName}.pedidos CASCADE;
            DROP TABLE IF EXISTS {schemaName}.produtos CASCADE;
            DROP TABLE IF EXISTS {schemaName}.clientes CASCADE;
        ";

        await tenantContext.Database.ExecuteSqlRawAsync(dropTablesSql);
        await tenantContext.DisposeAsync();

        logger.LogInformation("✓ Tabelas do tenant {TenantId} removidas com sucesso", tenantId);
    }

    private static async Task CleanAllTenantsAsync(IServiceProvider services, ILogger logger)
    {
        logger.LogInformation("Limpando dados de todos os tenants...");

        var tenantService = services.GetRequiredService<ITenantService>();
        var result = await tenantService.GetAllAsync();

        if (!result.Success || result.Data == null)
        {
            logger.LogError("Erro ao buscar tenants: {Error}", result.ErrorMessage);
            return;
        }

        foreach (var tenant in result.Data)
        {
            logger.LogInformation("Limpando tenant: {Identificador}", tenant.TenantIdentifier);
            await CleanTenantAsync(services, logger, tenant.TenantIdentifier);
        }

        logger.LogInformation("✓ Todos os tenants foram limpos!");
    }

    private static async Task InitializeSystemAsync(IServiceProvider services, ILogger logger)
    {
        logger.LogInformation("Inicializando sistema completo...\n");

        // 1. Aplicar migrations
        await MigrateDatabaseAsync(services, logger);
        System.Console.WriteLine();

        // 3. Criar usuario padrão
        await InitializeRolesAsync(services, logger);

        // 3. Criar tenants padrão
        logger.LogInformation("Criando tenants padrão...");
        var defaultTenants = new[]
        {
            new { TenantIdentificador = "supermercado-centro", Nome = "Supermercado Centro" },
            new { TenantIdentificador = "mercado-norte", Nome = "Mercado Norte" },
            new { TenantIdentificador = "loja-sul", Nome = "Loja Sul" }
        };

        var tenantService = services.GetRequiredService<ITenantService>();

        foreach (var tenantData in defaultTenants)
        {
            var allTenants = await tenantService.GetAllAsync();
            var exists = allTenants.Data?.Any(t => t.TenantIdentifier == tenantData.TenantIdentificador) ?? false;

            if (exists)
            {
                logger.LogInformation("Tenant {Identificador} já existe, pulando...", tenantData.TenantIdentificador);
                continue;
            }

            await CreateTenantAsync(services, logger, tenantData.TenantIdentificador, tenantData.Nome);
            System.Console.WriteLine();
        }

        logger.LogInformation("\n✓ Sistema inicializado com sucesso!");
    }

    private static async Task CheckTenantsDataAsync(IServiceProvider services, ILogger logger)
    {
        logger.LogInformation("Verificando dados nos tenants...\n");

        var tenantService = services.GetRequiredService<ITenantService>();
        var result = await tenantService.GetAllAsync();

        if (!result.Success || result.Data == null)
        {
            logger.LogError("Erro ao buscar tenants: {Error}", result.ErrorMessage);
            return;
        }

        System.Console.WriteLine("╔════════════════════════════════════════════════════════════════════════════╗");
        System.Console.WriteLine("║                         VERIFICAÇÃO DE DADOS DOS TENANTS                   ║");
        System.Console.WriteLine("╠════════════════════════════════════════════════════════════════════════════╣");

        var contextFactory = services.GetRequiredService<ITenantDbContextFactory>();

        foreach (var tenant in result.Data)
        {
            try
            {
                var tenantContext = await contextFactory.CreateDbContextAsync(tenant.TenantIdentifier);

                var produtosCount = await tenantContext.Produtos.CountAsync();
                var clientesCount = await tenantContext.Clientes.CountAsync();
                var pedidosCount = await tenantContext.Pedidos.CountAsync();

                System.Console.WriteLine($"║ Tenant: {tenant.TenantIdentifier,-30}                                   ║");
                System.Console.WriteLine($"║   Produtos: {produtosCount,-10} │ Clientes: {clientesCount,-10} │ Pedidos: {pedidosCount,-10}     ║");

                if (produtosCount > 0)
                {
                    System.Console.WriteLine($"║                                                                            ║");
                    System.Console.WriteLine($"║   Primeiros 3 Produtos:                                                    ║");
                    var primeiros3Produtos = await tenantContext.Produtos.Take(3).ToListAsync();
                    for (int i = 0; i < primeiros3Produtos.Count; i++)
                    {
                        var produto = primeiros3Produtos[i];
                        var nomeFormatado = produto.Nome.Length > 40 ? produto.Nome.Substring(0, 40) + "..." : produto.Nome;
                        System.Console.WriteLine($"║   {i + 1}. {nomeFormatado,-43} R$ {produto.Preco,8:F2}      ║");
                    }
                }

                System.Console.WriteLine("╠════════════════════════════════════════════════════════════════════════════╣");

                await tenantContext.DisposeAsync();
            }
            catch (Exception ex)
            {
                System.Console.WriteLine($"║ Tenant: {tenant.TenantIdentifier,-30}                                   ║");
                System.Console.WriteLine($"║   ERRO: {ex.Message,-64} ║");
                System.Console.WriteLine("╠════════════════════════════════════════════════════════════════════════════╣");
            }
        }

        System.Console.WriteLine("╚════════════════════════════════════════════════════════════════════════════╝\n");
    }

    private static async Task CompareEFvsSqlAsync(IServiceProvider services, ILogger logger)
    {
        logger.LogInformation("Comparando EF Core vs SQL Puro...\n");

        var tenantService = services.GetRequiredService<ITenantService>();
        var result = await tenantService.GetAllAsync();

        if (!result.Success || result.Data == null)
        {
            logger.LogError("Erro ao buscar tenants: {Error}", result.ErrorMessage);
            return;
        }

        System.Console.WriteLine("╔════════════════════════════════════════════════════════════════════════════╗");
        System.Console.WriteLine("║                     COMPARAÇÃO: EF CORE vs SQL PURO                        ║");
        System.Console.WriteLine("╠════════════════════════════════════════════════════════════════════════════╣");

        var contextFactory = services.GetRequiredService<ITenantDbContextFactory>();

        foreach (var tenant in result.Data)
        {
            try
            {
                var tenantContext = await contextFactory.CreateDbContextAsync(tenant.TenantIdentifier);

                System.Console.WriteLine($"║                                                                            ║");
                System.Console.WriteLine($"║ TENANT: {tenant.TenantIdentifier,-30}                                   ║");
                System.Console.WriteLine($"║ SCHEMA: {tenant.SchemaName,-30}                                   ║");
                System.Console.WriteLine($"║                                                                            ║");

                // 1. Buscar com EF Core usando FromSqlRaw com schema explícito
                System.Console.WriteLine($"║ === USANDO EF CORE (FromSqlRaw com schema explícito) ===                  ║");
#pragma warning disable EF1002
                var produtosEF = await tenantContext.Produtos
                    .FromSqlRaw($"SELECT * FROM \"{tenant.SchemaName}\".\"produtos\" LIMIT 3")
                    .AsNoTracking()
                    .ToListAsync();
#pragma warning restore EF1002

                for (int i = 0; i < produtosEF.Count; i++)
                {
                    var p = produtosEF[i];
                    var nomeFormatado = p.Nome.Length > 35 ? p.Nome.Substring(0, 35) + "..." : p.Nome;
                    System.Console.WriteLine($"║   {i + 1}. {nomeFormatado,-38} R$ {p.Preco,8:F2}           ║");
                }

                System.Console.WriteLine($"║                                                                            ║");

                // 2. Buscar com SQL Puro
                System.Console.WriteLine($"║ === USANDO SQL PURO (ExecuteSqlRaw) ===                                   ║");

                var connection = tenantContext.Database.GetDbConnection();
                await connection.OpenAsync();

                using var command = connection.CreateCommand();
                command.CommandText = $"SELECT id, nome, preco FROM {tenant.SchemaName}.produtos ORDER BY id LIMIT 3";

                using var reader = await command.ExecuteReaderAsync();
                int index = 1;
                while (await reader.ReadAsync())
                {
                    var id = reader.GetInt64(0);
                    var nome = reader.GetString(1);
                    var preco = reader.GetDecimal(2);
                    var nomeFormatado = nome.Length > 35 ? nome.Substring(0, 35) + "..." : nome;
                    System.Console.WriteLine($"║   {index}. {nomeFormatado,-38} R$ {preco,8:F2}           ║");
                    index++;
                }

                await connection.CloseAsync();

                System.Console.WriteLine("╠════════════════════════════════════════════════════════════════════════════╣");

                await tenantContext.DisposeAsync();
            }
            catch (Exception ex)
            {
                System.Console.WriteLine($"║ Tenant: {tenant.TenantIdentifier,-30}                                   ║");
                System.Console.WriteLine($"║   ERRO: {ex.Message,-64} ║");
                System.Console.WriteLine("╠════════════════════════════════════════════════════════════════════════════╣");
            }
        }

        System.Console.WriteLine("╚════════════════════════════════════════════════════════════════════════════╝\n");
    }

    private static async Task TestEFInsertAsync(IServiceProvider services, ILogger logger, string tenantId)
    {
        logger.LogInformation("Testando inserção com EF Core para tenant: {TenantId}\n", tenantId);

        var tenantService = services.GetRequiredService<ITenantService>();
        var contextFactory = services.GetRequiredService<ITenantDbContextFactory>();

        // Buscar o tenant
        var allTenants = await tenantService.GetAllAsync();
        var tenant = allTenants.Data?.FirstOrDefault(t => t.TenantIdentifier == tenantId);

        if (tenant == null)
        {
            logger.LogError("Tenant {TenantId} não encontrado", tenantId);
            return;
        }

        var tenantContext = await contextFactory.CreateDbContextAsync(tenantId);

        System.Console.WriteLine("╔════════════════════════════════════════════════════════════════════════════╗");
        System.Console.WriteLine("║                    TESTE DE INSERÇÃO COM ENTITY FRAMEWORK                  ║");
        System.Console.WriteLine("╠════════════════════════════════════════════════════════════════════════════╣");
        System.Console.WriteLine($"║ TENANT: {tenantId,-30}                                   ║");
        System.Console.WriteLine($"║ SCHEMA: {tenant.SchemaName,-30}                                   ║");
        System.Console.WriteLine("║                                                                            ║");

        try
        {
            // Limpar change tracker
            tenantContext.ChangeTracker.Clear();

            // 1. Criar um novo produto
            var novoProduto = new Domain.Entities.Produto(
                nome: "Produto Teste EF - " + Guid.NewGuid().ToString().Substring(0, 8),
                descricao: "Produto criado via EF Core para validar autoincrement",
                preco: 99.99m,
                estoqueAtual: 50,
                categoria: "Teste"
            );

            System.Console.WriteLine("║ ANTES DA INSERÇÃO:                                                          ║");
            System.Console.WriteLine($"║   ID (esperado 0): {novoProduto.Id}                                              ║");
            System.Console.WriteLine($"║   Nome: {novoProduto.Nome}");
            System.Console.WriteLine($"║   Preço: R$ {novoProduto.Preco:F2}                                             ║");

            // 2. Adicionar via AddAsync do Entity Framework
            await tenantContext.Produtos.AddAsync(novoProduto);
            System.Console.WriteLine("║                                                                            ║");
            System.Console.WriteLine("║ ✓ Produto adicionado via AddAsync                                         ║");

            // 3. Salvar as mudanças (aqui o banco gera o ID)
            await tenantContext.SaveChangesAsync();
            System.Console.WriteLine("║ ✓ SaveChangesAsync executado - ID gerado pelo banco                       ║");

            System.Console.WriteLine("║                                                                            ║");
            System.Console.WriteLine("║ APÓS DA INSERÇÃO:                                                          ║");
            System.Console.WriteLine($"║   ID GERADO: {novoProduto.Id,-10} ← Autoincrement do banco!                          ║");
            System.Console.WriteLine($"║   Nome: {novoProduto.Nome}");
            System.Console.WriteLine($"║   Preço: R$ {novoProduto.Preco:F2}                                             ║");

            // 4. Buscar o produto inserido direto do banco
            System.Console.WriteLine("║                                                                            ║");
            System.Console.WriteLine("║ VERIFICAÇÃO NO BANCO (usando EF Core):                                     ║");

            tenantContext.ChangeTracker.Clear();
            var produtoInserido = await tenantContext.Produtos
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Identifier == novoProduto.Identifier);

            if (produtoInserido != null)
            {
                System.Console.WriteLine($"║   ✓ Produto encontrado no banco                                            ║");
                System.Console.WriteLine($"║   ID: {produtoInserido.Id,-10} Nome: {produtoInserido.Nome,-35} ║");
                System.Console.WriteLine($"║   Criado em: {produtoInserido.DataCriacao:dd/MM/yyyy HH:mm:ss}                               ║");
            }
            else
            {
                System.Console.WriteLine($"║   ✗ Produto NÃO encontrado no banco                                       ║");
            }

            // 5. Verificar contagem total
            System.Console.WriteLine("║                                                                            ║");
            System.Console.WriteLine("║ ESTATÍSTICAS:                                                              ║");
            var totalProdutos = await tenantContext.Produtos.CountAsync();
            System.Console.WriteLine($"║   Total de produtos no schema: {totalProdutos}                                    ║");

            System.Console.WriteLine("║                                                                            ║");
            System.Console.WriteLine("║ ✓✓✓ TESTE CONCLUÍDO COM SUCESSO! ✓✓✓                                       ║");
            System.Console.WriteLine("║ O Entity Framework está funcionando corretamente com GENERATED ALWAYS      ║");

        }
        catch (Exception ex)
        {
            System.Console.WriteLine("║                                                                            ║");
            System.Console.WriteLine($"║ ✗ ERRO: {ex.Message,-64} ║");
            logger.LogError(ex, "Erro durante teste de inserção");
        }

        System.Console.WriteLine("╚════════════════════════════════════════════════════════════════════════════╝\n");

        await tenantContext.DisposeAsync();
    }
}
