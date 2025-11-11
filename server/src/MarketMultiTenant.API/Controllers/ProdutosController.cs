using MarketMultiTenant.API.Mappers;
using MarketMultiTenant.API.Models.Produtos;
using MarketMultiTenant.Application.Services;
using MarketMultiTenant.Infrastructure.Multitenancy;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MarketMultiTenant.API.Controllers
{
    [Authorize]
    public class ProdutosController : BaseApiController
    {
        private readonly IProdutoService _produtoService;
        private readonly ITenantContext _tenantContext;
        private readonly ILogger<ProdutosController> _logger;

        public ProdutosController(IProdutoService produtoService, ITenantContext tenantContext, ILogger<ProdutosController> logger)
        {
            _produtoService = produtoService;
            _tenantContext = tenantContext;
            _logger = logger;
        }

        /// <summary>
        /// Obtém todos os produtos do tenant
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<ProdutoResponse>), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("Iniciando busca de todos os produtos para tenant: {TenantId}", _tenantContext.TenantId);
                if (string.IsNullOrEmpty(_tenantContext.TenantId))
                    return BadRequest(new { error = "Tenant não identificado. Use header 'X-Tenant-Id'" });

                var result = await _produtoService.GetAllAsync(cancellationToken);
                if (result.Success)
                {
                    var response = result.Data.ToApiResponse();
                    _logger.LogInformation("Produtos obtidos com sucesso. Total: {Count}", response.Count());
                    return Ok(response);
                }
                _logger.LogWarning("Falha ao obter produtos: {Error}", result.ErrorMessage);
                return HandleResult(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro interno ao obter produtos.");
                return BadRequest(new { error = "Ocorreu um erro interno." });
            }
        }

        /// <summary>
        /// Obtém produtos paginados do tenant
        /// </summary>
        [HttpGet("paged")]
        [ProducesResponseType(typeof(PagedProdutosResponse), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> GetPaged([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10, CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("Iniciando busca paginada de produtos. Página: {Page}, Tamanho: {Size}", pageNumber, pageSize);
                if (string.IsNullOrEmpty(_tenantContext.TenantId))
                    return BadRequest(new { error = "Tenant não identificado. Use header 'X-Tenant-Id'" });

                var result = await _produtoService.GetPagedAsync(pageNumber, pageSize, cancellationToken);
                if (result.Success)
                {
                    var response = result.Data.ToApiResponse();
                    _logger.LogInformation("Produtos paginados obtidos com sucesso.");
                    return Ok(response);
                }
                _logger.LogWarning("Falha ao obter produtos paginados: {Error}", result.ErrorMessage);
                return HandleResult(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro interno ao obter produtos paginados.");
                return BadRequest(new { error = "Ocorreu um erro interno." });
            }
        }

        /// <summary>
        /// Obtém um produto por ID
        /// </summary>
        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(ProdutoResponse), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("Buscando produto por ID: {Id}", id);
                if (string.IsNullOrEmpty(_tenantContext.TenantId))
                    return BadRequest(new { error = "Tenant não identificado" });

                var result = await _produtoService.GetByIdAsync(id, cancellationToken);
                if (result.Success)
                {
                    var response = result.Data.ToApiResponse();
                    _logger.LogInformation("Produto encontrado: {Id}", id);
                    return Ok(response);
                }
                _logger.LogWarning("Produto não encontrado: {Id}. Erro: {Error}", id, result.ErrorMessage);
                return HandleResult(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro interno ao buscar produto: {Id}", id);
                return BadRequest(new { error = "Ocorreu um erro interno." });
            }
        }

        /// <summary>
        /// Obtém produtos por categoria
        /// </summary>
        [HttpGet("categoria/{categoria}")]
        [ProducesResponseType(typeof(IEnumerable<ProdutoResponse>), 200)]
        public async Task<IActionResult> GetByCategoria(string categoria, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("Buscando produtos por categoria: {Categoria}", categoria);
                if (string.IsNullOrEmpty(_tenantContext.TenantId))
                    return BadRequest(new { error = "Tenant não identificado" });

                var result = await _produtoService.GetByCategoriaAsync(categoria, cancellationToken);
                if (result.Success)
                {
                    var response = result.Data.ToApiResponse();
                    _logger.LogInformation("Produtos da categoria obtidos: {Categoria}", categoria);
                    return Ok(response);
                }
                _logger.LogWarning("Falha ao obter produtos da categoria: {Categoria}. Erro: {Error}", categoria, result.ErrorMessage);
                return HandleResult(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro interno ao buscar produtos por categoria: {Categoria}", categoria);
                return BadRequest(new { error = "Ocorreu um erro interno." });
            }
        }

        /// <summary>
        /// Cria um novo produto
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(ProdutoResponse), 201)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> Create([FromBody] CriarProdutoRequest request, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("Criando produto: {Nome}", request.Nome);
                if (string.IsNullOrEmpty(_tenantContext.TenantId))
                    return BadRequest(new { error = "Tenant não identificado" });

                var result = await _produtoService.CreateAsync(request.ToDto(), cancellationToken);

                if (result.Success && result.Data != null)
                {
                    var response = result.Data.ToApiResponse();
                    _logger.LogInformation("Produto criado: {Id}", response.Id);
                    return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
                }

                _logger.LogWarning("Falha ao criar produto: {Nome}. Erro: {Error}", request.Nome, result.ErrorMessage);
                return HandleResult(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro interno ao criar produto: {Nome}", request.Nome);
                return BadRequest(new { error = "Ocorreu um erro interno." });
            }
        }

        /// <summary>
        /// Atualiza um produto existente
        /// </summary>
        [HttpPut("{id:guid}")]
        [ProducesResponseType(typeof(ProdutoResponse), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> Update(Guid id, [FromBody] AtualizarProdutoRequest request, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("Atualizando produto: {Id}", id);
                if (string.IsNullOrEmpty(_tenantContext.TenantId))
                    return BadRequest(new { error = "Tenant não identificado" });

                var result = await _produtoService.UpdateAsync(id, request.ToDto(), cancellationToken);
                if (result.Success)
                {
                    var response = result.Data.ToApiResponse();
                    _logger.LogInformation("Produto atualizado: {Id}", id);
                    return Ok(response);
                }
                _logger.LogWarning("Falha ao atualizar produto: {Id}. Erro: {Error}", id, result.ErrorMessage);
                return HandleResult(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro interno ao atualizar produto: {Id}", id);
                return BadRequest(new { error = "Ocorreu um erro interno." });
            }
        }

        /// <summary>
        /// Atualiza o estoque de um produto
        /// </summary>
        [HttpPatch("{id:guid}/estoque")]
        [ProducesResponseType(typeof(ProdutoResponse), 200)]
        public async Task<IActionResult> AtualizarEstoque(Guid id, [FromBody] AtualizarEstoqueRequest request, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("Atualizando estoque do produto: {Id}, Quantidade: {Quantidade}", id, request.Quantidade);
                if (string.IsNullOrEmpty(_tenantContext.TenantId))
                    return BadRequest(new { error = "Tenant não identificado" });

                var result = await _produtoService.AtualizarEstoqueAsync(id, request.Quantidade, cancellationToken);
                if (result.Success)
                {
                    var response = result.Data.ToApiResponse();
                    _logger.LogInformation("Estoque atualizado: {Id}", id);
                    return Ok(response);
                }
                _logger.LogWarning("Falha ao atualizar estoque: {Id}. Erro: {Error}", id, result.ErrorMessage);
                return HandleResult(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro interno ao atualizar estoque: {Id}", id);
                return BadRequest(new { error = "Ocorreu um erro interno." });
            }
        }

        /// <summary>
        /// Remove um produto
        /// </summary>
        [HttpDelete("{id:guid}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("Deletando produto: {Id}", id);
                if (string.IsNullOrEmpty(_tenantContext.TenantId))
                    return BadRequest(new { error = "Tenant não identificado" });

                var result = await _produtoService.DeleteAsync(id, cancellationToken);
                _logger.LogInformation("Produto deletado: {Id}", id);
                return HandleResult(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro interno ao deletar produto: {Id}", id);
                return BadRequest(new { error = "Ocorreu um erro interno." });
            }
        }
    }
}
