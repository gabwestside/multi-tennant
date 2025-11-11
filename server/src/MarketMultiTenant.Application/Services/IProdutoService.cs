using MarketMultiTenant.Application.DTOs;
using MarketMultiTenant.Application.DTOs.Common;

namespace MarketMultiTenant.Application.Services
{
    public interface IProdutoService
    {
        Task<Result<IEnumerable<ProdutoDto>>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<Result<PagedResult<ProdutoDto>>> GetPagedAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);
        Task<Result<ProdutoDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<Result<IEnumerable<ProdutoDto>>> GetByCategoriaAsync(string categoria, CancellationToken cancellationToken = default);
        Task<Result<ProdutoDto>> CreateAsync(CriarProdutoRequest request, CancellationToken cancellationToken = default);
        Task<Result<ProdutoDto>> UpdateAsync(Guid id, AtualizarProdutoRequest request, CancellationToken cancellationToken = default);
        Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
        Task<Result<ProdutoDto>> AtualizarEstoqueAsync(Guid id, int quantidade, CancellationToken cancellationToken = default);
    }

}
