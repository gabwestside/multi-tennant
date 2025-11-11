using MarketMultiTenant.API.Mappers;
using MarketMultiTenant.API.Models.Clientes;
using MarketMultiTenant.Application.Services;
using MarketMultiTenant.Infrastructure.Multitenancy;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MarketMultiTenant.API.Controllers
{
    [Authorize]
    public class ClientesController : BaseApiController
    {
        private readonly IClienteService _clienteService;
        private readonly ITenantContext _tenantContext;
        private readonly ILogger<ClientesController> _logger;

        public ClientesController(IClienteService clienteService, ITenantContext tenantContext, ILogger<ClientesController> logger)
        {
            _clienteService = clienteService;
            _tenantContext = tenantContext;
            _logger = logger;
        }

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<ClienteResponse>), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("Iniciando busca de todos os clientes para tenant: {TenantId}", _tenantContext.TenantId);
                if (string.IsNullOrEmpty(_tenantContext.TenantId))
                    return BadRequest(new { error = "Tenant não identificado" });

                var result = await _clienteService.GetAllAsync(cancellationToken);
                if (result.Success)
                {
                    var response = result.Data.ToApiResponse();
                    _logger.LogInformation("Clientes obtidos com sucesso. Total: {Count}", response.Count());
                    return Ok(response);
                }
                _logger.LogWarning("Falha ao obter clientes: {Error}", result.ErrorMessage);
                return BadRequest(new { error = result.ErrorMessage });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro interno ao obter clientes.");
                return BadRequest(new { error = "Ocorreu um erro interno." });
            }
        }

        [HttpGet("paged")]
        [ProducesResponseType(typeof(PagedClientesResponse), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> GetPaged([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10, CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("Iniciando busca paginada de clientes. Página: {Page}, Tamanho: {Size}", pageNumber, pageSize);
                if (string.IsNullOrEmpty(_tenantContext.TenantId))
                    return BadRequest(new { error = "Tenant não identificado" });

                var result = await _clienteService.GetPagedAsync(pageNumber, pageSize, cancellationToken);
                if (result.Success)
                {
                    var response = result.Data.ToApiResponse();
                    _logger.LogInformation("Clientes paginados obtidos com sucesso.");
                    return Ok(response);
                }
                _logger.LogWarning("Falha ao obter clientes paginados: {Error}", result.ErrorMessage);
                return BadRequest(new { error = result.ErrorMessage });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro interno ao obter clientes paginados.");
                return BadRequest(new { error = "Ocorreu um erro interno." });
            }
        }

        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(ClienteResponse), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("Buscando cliente por ID: {Id}", id);
                if (string.IsNullOrEmpty(_tenantContext.TenantId))
                    return BadRequest(new { error = "Tenant não identificado" });

                var result = await _clienteService.GetByIdAsync(id, cancellationToken);
                if (result.Success)
                {
                    var response = result.Data.ToApiResponse();
                    _logger.LogInformation("Cliente encontrado: {Id}", id);
                    return Ok(response);
                }
                _logger.LogWarning("Cliente não encontrado: {Id}. Erro: {Error}", id, result.ErrorMessage);
                return NotFound(new { error = result.ErrorMessage });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro interno ao buscar cliente: {Id}", id);
                return BadRequest(new { error = "Ocorreu um erro interno." });
            }
        }

        [HttpGet("{id:guid}/pedidos")]
        [ProducesResponseType(typeof(ClienteComPedidosResponse), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetWithPedidos(Guid id, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("Buscando cliente com pedidos: {Id}", id);
                if (string.IsNullOrEmpty(_tenantContext.TenantId))
                    return BadRequest(new { error = "Tenant não identificado" });

                var result = await _clienteService.GetWithPedidosAsync(id, cancellationToken);
                if (result.Success)
                {
                    var response = result.Data.ToApiResponse();
                    _logger.LogInformation("Cliente com pedidos obtido: {Id}", id);
                    return Ok(response);
                }
                _logger.LogWarning("Falha ao obter cliente com pedidos: {Id}. Erro: {Error}", id, result.ErrorMessage);
                return NotFound(new { error = result.ErrorMessage });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro interno ao buscar cliente com pedidos: {Id}", id);
                return BadRequest(new { error = "Ocorreu um erro interno." });
            }
        }

        [HttpPost]
        [ProducesResponseType(typeof(ClienteResponse), 201)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> Create([FromBody] CriarClienteRequest request, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("Criando cliente: {Nome}", request.Nome);
                if (string.IsNullOrEmpty(_tenantContext.TenantId))
                    return BadRequest(new { error = "Tenant não identificado" });

                var result = await _clienteService.CreateAsync(request.ToDto(), cancellationToken);

                if (result.Success && result.Data != null)
                {
                    var response = result.Data.ToApiResponse();
                    _logger.LogInformation("Cliente criado: {Id}", response.Id);
                    return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
                }

                _logger.LogWarning("Falha ao criar cliente: {Nome}. Erro: {Error}", request.Nome, result.ErrorMessage);
                return BadRequest(new { error = result.ErrorMessage });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro interno ao criar cliente: {Nome}", request.Nome);
                return BadRequest(new { error = "Ocorreu um erro interno." });
            }
        }

        [HttpPut("{id:guid}")]
        [ProducesResponseType(typeof(ClienteResponse), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> Update(Guid id, [FromBody] AtualizarClienteRequest request, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("Atualizando cliente: {Id}", id);
                if (string.IsNullOrEmpty(_tenantContext.TenantId))
                    return BadRequest(new { error = "Tenant não identificado" });

                var result = await _clienteService.UpdateAsync(id, request.ToDto(), cancellationToken);
                if (result.Success)
                {
                    var response = result.Data.ToApiResponse();
                    _logger.LogInformation("Cliente atualizado: {Id}", id);
                    return Ok(response);
                }
                _logger.LogWarning("Falha ao atualizar cliente: {Id}. Erro: {Error}", id, result.ErrorMessage);
                return BadRequest(new { error = result.ErrorMessage });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro interno ao atualizar cliente: {Id}", id);
                return BadRequest(new { error = "Ocorreu um erro interno." });
            }
        }

        [HttpDelete("{id:guid}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("Deletando cliente: {Id}", id);
                if (string.IsNullOrEmpty(_tenantContext.TenantId))
                    return BadRequest(new { error = "Tenant não identificado" });

                var result = await _clienteService.DeleteAsync(id, cancellationToken);
                _logger.LogInformation("Cliente deletado: {Id}", id);
                return HandleResult(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro interno ao deletar cliente: {Id}", id);
                return BadRequest(new { error = "Ocorreu um erro interno." });
            }
        }
    }
}
