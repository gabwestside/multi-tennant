using MarketMultiTenant.API.Mappers;
using MarketMultiTenant.API.Models.Pedidos;
using MarketMultiTenant.Application.Services;
using MarketMultiTenant.Infrastructure.Multitenancy;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MarketMultiTenant.API.Controllers
{
    [Authorize]
    public class PedidosController : BaseApiController
    {
        private readonly IPedidoService _pedidoService;
        private readonly ITenantContext _tenantContext;
        private readonly ILogger<PedidosController> _logger;

        public PedidosController(IPedidoService pedidoService, ITenantContext tenantContext, ILogger<PedidosController> logger)
        {
            _pedidoService = pedidoService;
            _tenantContext = tenantContext;
            _logger = logger;
        }

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<PedidoResponse>), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("Iniciando busca de todos os pedidos para tenant: {TenantId}", _tenantContext.TenantId);
                if (string.IsNullOrEmpty(_tenantContext.TenantId))
                    return BadRequest(new { error = "Tenant não identificado" });

                var result = await _pedidoService.GetAllAsync(cancellationToken);
                if (result.Success)
                {
                    var response = result.Data.ToApiResponse();
                    _logger.LogInformation("Pedidos obtidos com sucesso. Total: {Count}", response.Count());
                    return Ok(response);
                }
                _logger.LogWarning("Falha ao obter pedidos: {Error}", result.ErrorMessage);
                return BadRequest(new { error = result.ErrorMessage });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro interno ao obter pedidos.");
                return BadRequest(new { error = "Ocorreu um erro interno." });
            }
        }

        [HttpGet("paged")]
        [ProducesResponseType(typeof(PagedPedidosResponse), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> GetPaged([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10, CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("Iniciando busca paginada de pedidos. Página: {Page}, Tamanho: {Size}", pageNumber, pageSize);
                if (string.IsNullOrEmpty(_tenantContext.TenantId))
                    return BadRequest(new { error = "Tenant não identificado" });

                var result = await _pedidoService.GetPagedAsync(pageNumber, pageSize, cancellationToken);
                if (result.Success)
                {
                    var response = result.Data.ToApiResponse();
                    _logger.LogInformation("Pedidos paginados obtidos com sucesso.");
                    return Ok(response);
                }
                _logger.LogWarning("Falha ao obter pedidos paginados: {Error}", result.ErrorMessage);
                return HandleResult(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro interno ao obter pedidos paginados.");
                return BadRequest(new { error = "Ocorreu um erro interno." });
            }
        }

        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(PedidoResponse), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("Buscando pedido por ID: {Id}", id);
                if (string.IsNullOrEmpty(_tenantContext.TenantId))
                    return BadRequest(new { error = "Tenant não identificado" });

                var result = await _pedidoService.GetByIdAsync(id, cancellationToken);
                if (result.Success)
                {
                    var response = result.Data.ToApiResponse();
                    _logger.LogInformation("Pedido encontrado: {Id}", id);
                    return Ok(response);
                }
                _logger.LogWarning("Pedido não encontrado: {Id}. Erro: {Error}", id, result.ErrorMessage);
                return HandleResult(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro interno ao buscar pedido: {Id}", id);
                return BadRequest(new { error = "Ocorreu um erro interno." });
            }
        }

        [HttpGet("cliente/{clienteId:guid}")]
        [ProducesResponseType(typeof(IEnumerable<PedidoResponse>), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> GetByCliente(Guid clienteId, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("Buscando pedidos por cliente: {ClienteId}", clienteId);
                if (string.IsNullOrEmpty(_tenantContext.TenantId))
                    return BadRequest(new { error = "Tenant não identificado" });

                var result = await _pedidoService.GetByClienteIdAsync(clienteId, cancellationToken);
                if (result.Success)
                {
                    var response = result.Data.ToApiResponse();
                    _logger.LogInformation("Pedidos do cliente obtidos: {ClienteId}", clienteId);
                    return Ok(response);
                }
                _logger.LogWarning("Falha ao obter pedidos do cliente: {ClienteId}. Erro: {Error}", clienteId, result.ErrorMessage);
                return HandleResult(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro interno ao buscar pedidos do cliente: {ClienteId}", clienteId);
                return BadRequest(new { error = "Ocorreu um erro interno." });
            }
        }

        [HttpPost]
        [ProducesResponseType(typeof(PedidoResponse), 201)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> Create([FromBody] CriarPedidoRequest request, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("Criando pedido para cliente: {ClienteId}", request.ClienteId);
                if (string.IsNullOrEmpty(_tenantContext.TenantId))
                    return BadRequest(new { error = "Tenant não identificado" });

                var result = await _pedidoService.CreateAsync(request.ToDto(), cancellationToken);

                if (result.Success && result.Data != null)
                {
                    var response = result.Data.ToApiResponse();
                    _logger.LogInformation("Pedido criado: {Id}", response.Id);
                    return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
                }

                _logger.LogWarning("Falha ao criar pedido. Erro: {Error}", result.ErrorMessage);
                return HandleResult(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro interno ao criar pedido.");
                return BadRequest(new { error = "Ocorreu um erro interno." });
            }
        }

        [HttpPatch("{id:guid}/processar")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> Processar(Guid id, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("Processando pedido: {Id}", id);
                if (string.IsNullOrEmpty(_tenantContext.TenantId))
                    return BadRequest(new { error = "Tenant não identificado" });

                var result = await _pedidoService.ProcessarPedidoAsync(id, cancellationToken);
                _logger.LogInformation("Pedido processado: {Id}", id);
                return HandleResult(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro interno ao processar pedido: {Id}", id);
                return BadRequest(new { error = "Ocorreu um erro interno." });
            }
        }

        [HttpPatch("{id:guid}/concluir")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> Concluir(Guid id, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("Concluindo pedido: {Id}", id);
                if (string.IsNullOrEmpty(_tenantContext.TenantId))
                    return BadRequest(new { error = "Tenant não identificado" });

                var result = await _pedidoService.ConcluirPedidoAsync(id, cancellationToken);
                _logger.LogInformation("Pedido concluído: {Id}", id);
                return HandleResult(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro interno ao concluir pedido: {Id}", id);
                return BadRequest(new { error = "Ocorreu um erro interno." });
            }
        }

        [HttpPatch("{id:guid}/cancelar")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> Cancelar(Guid id, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("Cancelando pedido: {Id}", id);
                if (string.IsNullOrEmpty(_tenantContext.TenantId))
                    return BadRequest(new { error = "Tenant não identificado" });

                var result = await _pedidoService.CancelarPedidoAsync(id, cancellationToken);
                _logger.LogInformation("Pedido cancelado: {Id}", id);
                return HandleResult(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro interno ao cancelar pedido: {Id}", id);
                return BadRequest(new { error = "Ocorreu um erro interno." });
            }
        }
    }
}
