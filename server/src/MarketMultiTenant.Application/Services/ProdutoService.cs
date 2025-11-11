using MarketMultiTenant.Application.DTOs;
using MarketMultiTenant.Application.DTOs.Common;
using MarketMultiTenant.Domain.Entities;
using MarketMultiTenant.Domain.Repositories;

namespace MarketMultiTenant.Application.Services
{
    public class ProdutoService : IProdutoService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ProdutoService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<IEnumerable<ProdutoDto>>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                var produtos = await _unitOfWork.Produtos.GetAllAsync(cancellationToken);
                var produtosDto = produtos.Select(MapToDto);
                return Result<IEnumerable<ProdutoDto>>.Ok(produtosDto);
            }
            catch (Exception ex)
            {
                return Result<IEnumerable<ProdutoDto>>.Fail($"Erro ao buscar produtos: {ex.Message}");
            }
        }

        public async Task<Result<PagedResult<ProdutoDto>>> GetPagedAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
        {
            try
            {
                if (pageNumber < 1) pageNumber = 1;
                if (pageSize < 1) pageSize = 10;
                if (pageSize > 100) pageSize = 100; // Limite máximo

                var (items, totalCount) = await _unitOfWork.Produtos.GetPagedAsync(pageNumber, pageSize, cancellationToken);
                var produtosDto = items.Select(MapToDto);

                var pagedResult = new PagedResult<ProdutoDto>(produtosDto, pageNumber, pageSize, totalCount);
                return Result<PagedResult<ProdutoDto>>.Ok(pagedResult);
            }
            catch (Exception ex)
            {
                return Result<PagedResult<ProdutoDto>>.Fail($"Erro ao buscar produtos paginados: {ex.Message}");
            }
        }

        public async Task<Result<ProdutoDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            try
            {
                var produto = await _unitOfWork.Produtos.GetByIdentifierAsync(id, cancellationToken);

                if (produto == null)
                    return Result<ProdutoDto>.Fail("Produto não encontrado");

                return Result<ProdutoDto>.Ok(MapToDto(produto));
            }
            catch (Exception ex)
            {
                return Result<ProdutoDto>.Fail($"Erro ao buscar produto: {ex.Message}");
            }
        }

        public async Task<Result<IEnumerable<ProdutoDto>>> GetByCategoriaAsync(string categoria, CancellationToken cancellationToken = default)
        {
            try
            {
                var produtos = await _unitOfWork.Produtos.GetByCategoriaAsync(categoria, cancellationToken);
                var produtosDto = produtos.Select(MapToDto);
                return Result<IEnumerable<ProdutoDto>>.Ok(produtosDto);
            }
            catch (Exception ex)
            {
                return Result<IEnumerable<ProdutoDto>>.Fail($"Erro ao buscar produtos: {ex.Message}");
            }
        }

        public async Task<Result<ProdutoDto>> CreateAsync(CriarProdutoRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                if (await _unitOfWork.Produtos.ExistsByNomeAsync(request.Nome, cancellationToken))
                    return Result<ProdutoDto>.Fail("Já existe um produto com este nome");

                var produto = new Produto(
                    request.Nome,
                    request.Descricao,
                    request.Preco,
                    request.EstoqueAtual,
                    request.Categoria
                );

                await _unitOfWork.Produtos.AddAsync(produto, cancellationToken);
                await _unitOfWork.CommitAsync(cancellationToken);

                return Result<ProdutoDto>.Ok(MapToDto(produto));
            }
            catch (ArgumentException ex)
            {
                return Result<ProdutoDto>.Fail(ex.Message);
            }
            catch (Exception ex)
            {
                return Result<ProdutoDto>.Fail($"Erro ao criar produto: {ex.Message}");
            }
        }

        public async Task<Result<ProdutoDto>> UpdateAsync(Guid id, AtualizarProdutoRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                var produto = await _unitOfWork.Produtos.GetByIdentifierAsync(id, cancellationToken);

                if (produto == null)
                    return Result<ProdutoDto>.Fail("Produto não encontrado");

                produto.AtualizarInformacoes(request.Nome, request.Descricao, request.Categoria);
                produto.AtualizarPreco(request.Preco);
                produto.AtualizarEstoque(request.EstoqueAtual - produto.EstoqueAtual);
                produto.AtualizarDataModificacao();

                await _unitOfWork.Produtos.UpdateAsync(produto, cancellationToken);
                await _unitOfWork.CommitAsync(cancellationToken);

                return Result<ProdutoDto>.Ok(MapToDto(produto));
            }
            catch (ArgumentException ex)
            {
                return Result<ProdutoDto>.Fail(ex.Message);
            }
            catch (Exception ex)
            {
                return Result<ProdutoDto>.Fail($"Erro ao atualizar produto: {ex.Message}");
            }
        }

        public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            try
            {
                var produto = await _unitOfWork.Produtos.GetByIdentifierAsync(id, cancellationToken);

                if (produto == null)
                    return Result.Fail("Produto não encontrado");

                await _unitOfWork.Produtos.DeleteAsync(produto, cancellationToken);
                await _unitOfWork.CommitAsync(cancellationToken);

                return Result.Ok();
            }
            catch (Exception ex)
            {
                return Result.Fail($"Erro ao deletar produto: {ex.Message}");
            }
        }

        public async Task<Result<ProdutoDto>> AtualizarEstoqueAsync(Guid id, int quantidade, CancellationToken cancellationToken = default)
        {
            try
            {
                var produto = await _unitOfWork.Produtos.GetByIdentifierAsync(id, cancellationToken);

                if (produto == null)
                    return Result<ProdutoDto>.Fail("Produto não encontrado");

                produto.AtualizarEstoque(quantidade);
                produto.AtualizarDataModificacao();

                await _unitOfWork.Produtos.UpdateAsync(produto, cancellationToken);
                await _unitOfWork.CommitAsync(cancellationToken);

                return Result<ProdutoDto>.Ok(MapToDto(produto));
            }
            catch (InvalidOperationException ex)
            {
                return Result<ProdutoDto>.Fail(ex.Message);
            }
            catch (Exception ex)
            {
                return Result<ProdutoDto>.Fail($"Erro ao atualizar estoque: {ex.Message}");
            }
        }

        private static ProdutoDto MapToDto(Produto produto)
        {
            return new ProdutoDto(
                produto.Identifier,
                produto.Nome,
                produto.Descricao,
                produto.Preco,
                produto.EstoqueAtual,
                produto.Categoria,
                produto.DataCriacao
            );
        }
    }
}
