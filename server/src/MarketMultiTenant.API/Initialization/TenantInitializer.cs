using MarketMultiTenant.API.Initialization.Models;
using MarketMultiTenant.Application.DTOs;
using MarketMultiTenant.Application.Services;

namespace MarketMultiTenant.API.Initialization
{
    public class TenantInitializer
    {
        private readonly ITenantService _tenantService;
        private readonly ILogger<TenantInitializer> _logger;
        private readonly ConfigurationSettings _configurationSettings;

        public TenantInitializer(ITenantService tenantService, ILogger<TenantInitializer> logger, IConfiguration configuration)
        {
            _logger = logger;
            _tenantService = tenantService;
            _configurationSettings = configuration.GetSection("ConfigurationSettings").Get<ConfigurationSettings>() ?? new ConfigurationSettings();
        }

        public async Task InitializeAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("Verificando tenants iniciais...");

                if (!string.IsNullOrEmpty(_configurationSettings.DefaultTenantIdentifier) && !string.IsNullOrEmpty(_configurationSettings.DefaultTenantName))
                {
                    await CreateTenantIfNotExistsAsync(_configurationSettings.DefaultTenantIdentifier, _configurationSettings.DefaultTenantName, cancellationToken);
                }

                _logger.LogInformation("Inicialização de tenants concluída!");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro durante a inicialização de tenants");
                throw;
            }
        }

        private async Task CreateTenantIfNotExistsAsync(string identificador, string nome, CancellationToken cancellationToken)
        {
            try
            {
                // Verificar se tenant já existe
                var allTenants = await _tenantService.GetAllAsync(cancellationToken);
                var existingTenant = allTenants.Data?.FirstOrDefault(t => t.TenantIdentifier == identificador);

                if (existingTenant != null)
                {
                    _logger.LogInformation("Tenant {Identificador} já existe, pulando...", identificador);
                    return;
                }

                // Criar tenant (isso cria o schema e tabelas, mas NÃO popula dados)
                // O seed de dados deve ser feito manualmente via Console Application
                var createResult = await _tenantService.CreateAsync(
                    new CriarTenantRequest(TenantIdentificador: identificador, Nome: nome),
                    seedData: false, // NÃO popular dados automaticamente
                    cancellationToken
                );

                if (createResult.Success)
                {
                    _logger.LogInformation("Tenant {Identificador} criado com sucesso! Use o Console App para popular dados.", identificador);
                }
                else
                {
                    _logger.LogError("Erro ao criar tenant {Identificador}: {Error}", identificador, createResult.ErrorMessage);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao criar tenant {Identificador}", identificador);
            }
        }
    }
}
