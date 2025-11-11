using MarketMultiTenant.Application.DTOs;
using MarketMultiTenant.Application.DTOs.Common;
using MarketMultiTenant.Domain.Entities;
using MarketMultiTenant.Domain.Repositories;
using MarketMultiTenant.Infrastructure.Data;
using MarketMultiTenant.Infrastructure.Multitenancy;
using Microsoft.Extensions.Configuration;

namespace MarketMultiTenant.Application.Services
{
    public class TenantService : ITenantService
    {
        private readonly ITenantRepository _tenantRepository;
        private readonly ITenantResolver _tenantResolver;
        private readonly ITenantDbContextFactory _contextFactory;
        private readonly IConfiguration _configuration;
        private readonly MasterDbContext _masterContext;
        private readonly TenantDataSeeder _dataSeeder;

        public TenantService(
            ITenantRepository tenantRepository,
            ITenantResolver tenantResolver,
            ITenantDbContextFactory contextFactory,
            IConfiguration configuration,
            MasterDbContext masterContext,
            TenantDataSeeder dataSeeder)
        {
            _tenantRepository = tenantRepository;
            _tenantResolver = tenantResolver;
            _contextFactory = contextFactory;
            _configuration = configuration;
            _masterContext = masterContext;
            _dataSeeder = dataSeeder;
        }

        public async Task<Result<IEnumerable<TenantDto>>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                var tenants = await _tenantRepository.GetAllAsync(cancellationToken);
                var tenantsDto = tenants.Select(MapToDto);
                return Result<IEnumerable<TenantDto>>.Ok(tenantsDto);
            }
            catch (Exception ex)
            {
                return Result<IEnumerable<TenantDto>>.Fail($"Erro ao buscar tenants: {ex.Message}");
            }
        }

        public async Task<Result<TenantDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            try
            {
                var tenant = await _tenantRepository.GetByIdentifierAsync(id, cancellationToken);
                if (tenant == null)
                    return Result<TenantDto>.Fail($"Tenant com identifier '{id}' não encontrado");

                return Result<TenantDto>.Ok(MapToDto(tenant));
            }
            catch (Exception ex)
            {
                return Result<TenantDto>.Fail($"Erro ao buscar tenant: {ex.Message}");
            }
        }

        public async Task<Result<TenantDto>> CreateAsync(CriarTenantRequest request, bool seedData = true, CancellationToken cancellationToken = default)
        {
            try
            {
                // Validar se já existe
                if (await _tenantRepository.ExistsByTenantIdentifierAsync(request.TenantIdentificador, cancellationToken))
                    return Result<TenantDto>.Fail($"Tenant com identificador '{request.TenantIdentificador}' já existe");

                // Criar tenant
                var tenant = new Tenant(request.TenantIdentificador, request.Nome);
                await _tenantRepository.AddAsync(tenant, cancellationToken);

                // Salvar as mudanças no banco
                await _masterContext.SaveChangesAsync(cancellationToken);

                // Criar schema no PostgreSQL
                await _tenantResolver.CriarSchemaAsync(tenant.SchemaName, cancellationToken);

                // Aplicar migrations e seed de dados iniciais (apenas se solicitado)
                if (seedData)
                {
                    await _dataSeeder.SeedAsync(tenant.TenantIdentifier, cancellationToken);
                }
                else
                {
                    try
                    {
                        await _dataSeeder.CreateTenantTablesIfNotExistAsync(tenant.TenantIdentifier, cancellationToken);
                    }
                    catch (Exception ex)
                    {

                    }
                }

                return Result<TenantDto>.Ok(MapToDto(tenant));
            }
            catch (ArgumentException ex)
            {
                return Result<TenantDto>.Fail(ex.Message);
            }
            catch (Exception ex)
            {
                return Result<TenantDto>.Fail($"Erro ao criar tenant: {ex.Message}");
            }
        }

        public async Task<Result<TenantDto>> AtivarAsync(Guid id, CancellationToken cancellationToken = default)
        {
            try
            {
                var tenant = await _tenantRepository.GetByIdentifierAsync(id, cancellationToken);
                if (tenant == null)
                    return Result<TenantDto>.Fail($"Tenant com identifier '{id}' não encontrado");

                tenant.Ativar();
                tenant.AtualizarDataModificacao();
                await _tenantRepository.UpdateAsync(tenant, cancellationToken);

                return Result<TenantDto>.Ok(MapToDto(tenant));
            }
            catch (Exception ex)
            {
                return Result<TenantDto>.Fail($"Erro ao ativar tenant: {ex.Message}");
            }
        }

        public async Task<Result<TenantDto>> DesativarAsync(Guid id, CancellationToken cancellationToken = default)
        {
            try
            {
                var tenant = await _tenantRepository.GetByIdentifierAsync(id, cancellationToken);
                if (tenant == null)
                    return Result<TenantDto>.Fail($"Tenant com identifier '{id}' não encontrado");

                tenant.Desativar();
                tenant.AtualizarDataModificacao();
                await _tenantRepository.UpdateAsync(tenant, cancellationToken);

                return Result<TenantDto>.Ok(MapToDto(tenant));
            }
            catch (Exception ex)
            {
                return Result<TenantDto>.Fail($"Erro ao desativar tenant: {ex.Message}");
            }
        }

        private static TenantDto MapToDto(Tenant tenant)
        {
            return new TenantDto(
                tenant.Identifier,
                tenant.TenantIdentifier,
                tenant.Nome,
                tenant.SchemaName,
                tenant.Ativo,
                tenant.DataCriacao
            );
        }
    }
}
