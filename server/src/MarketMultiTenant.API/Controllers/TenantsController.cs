using MarketMultiTenant.API.Mappers;
using MarketMultiTenant.API.Models.Tenants;
using MarketMultiTenant.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MarketMultiTenant.API.Controllers
{
    [Authorize(Roles = "Admin")]
    public class TenantsController : BaseApiController
    {
        private readonly ITenantService _tenantService;
        private readonly ILogger<TenantsController> _logger;

        public TenantsController(ITenantService tenantService, ILogger<TenantsController> logger)
        {
            _tenantService = tenantService;
            _logger = logger;
        }

        /// <summary>
        /// Lista todos os tenants (supermercados)
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<TenantResponse>), 200)]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("Iniciando busca de todos os tenants.");
                var result = await _tenantService.GetAllAsync(cancellationToken);
                if (result.Success)
                {
                    var response = result.Data.ToApiResponse();
                    _logger.LogInformation("Busca de tenants concluída com sucesso. Total: {Count}", response.Count());
                    return Ok(response);
                }
                _logger.LogWarning("Falha na busca de tenants: {Error}", result.ErrorMessage);
                return HandleResult(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro interno ao buscar tenants.");
                return BadRequest(new { error = "Ocorreu um erro interno." });
            }
        }

        /// <summary>
        /// Obtém um tenant por ID
        /// </summary>
        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(TenantResponse), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("Iniciando busca do tenant com ID: {Id}", id);
                var result = await _tenantService.GetByIdAsync(id, cancellationToken);
                if (result.Success)
                {
                    var response = result.Data.ToApiResponse();
                    _logger.LogInformation("Tenant encontrado: {Id}", id);
                    return Ok(response);
                }
                _logger.LogWarning("Tenant não encontrado: {Id}. Erro: {Error}", id, result.ErrorMessage);
                return HandleResult(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro interno ao buscar tenant com ID: {Id}", id);
                return BadRequest(new { error = "Ocorreu um erro interno." });
            }
        }

        /// <summary>
        /// Cria um novo tenant (supermercado) e seu schema isolado
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(TenantResponse), 201)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> Create([FromBody] CriarTenantRequest request, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("Iniciando criação de tenant: {Identificador}", request.Identificador);
                // Criar tenant COM seed de dados (comportamento padrão da API)
                var result = await _tenantService.CreateAsync(request.ToDto(), seedData: false, cancellationToken);

                if (result.Success && result.Data != null)
                {
                    var response = result.Data.ToApiResponse();
                    _logger.LogInformation("Tenant criado com sucesso: {Id}", response.Id);
                    return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
                }

                _logger.LogWarning("Falha na criação do tenant: {Identificador}. Erro: {Error}", request.Identificador, result.ErrorMessage);
                return HandleResult(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro interno ao criar tenant: {Identificador}", request.Identificador);
                return BadRequest(new { error = "Ocorreu um erro interno." });
            }
        }

        /// <summary>
        /// Ativa um tenant
        /// </summary>
        [HttpPatch("{id:guid}/ativar")]
        [ProducesResponseType(typeof(TenantResponse), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> Ativar(Guid id, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("Iniciando ativação do tenant: {Id}", id);
                var result = await _tenantService.AtivarAsync(id, cancellationToken);
                if (result.Success)
                {
                    var response = result.Data.ToApiResponse();
                    _logger.LogInformation("Tenant ativado: {Id}", id);
                    return Ok(response);
                }
                _logger.LogWarning("Falha na ativação do tenant: {Id}. Erro: {Error}", id, result.ErrorMessage);
                return HandleResult(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro interno ao ativar tenant: {Id}", id);
                return BadRequest(new { error = "Ocorreu um erro interno." });
            }
        }

        /// <summary>
        /// Desativa um tenant
        /// </summary>
        [HttpPatch("{id:guid}/desativar")]
        [ProducesResponseType(typeof(TenantResponse), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> Desativar(Guid id, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("Iniciando desativação do tenant: {Id}", id);
                var result = await _tenantService.DesativarAsync(id, cancellationToken);
                if (result.Success)
                {
                    var response = result.Data.ToApiResponse();
                    _logger.LogInformation("Tenant desativado: {Id}", id);
                    return Ok(response);
                }
                _logger.LogWarning("Falha na desativação do tenant: {Id}. Erro: {Error}", id, result.ErrorMessage);
                return HandleResult(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro interno ao desativar tenant: {Id}", id);
                return BadRequest(new { error = "Ocorreu um erro interno." });
            }
        }
    }
}
