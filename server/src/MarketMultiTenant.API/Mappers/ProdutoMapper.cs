using MarketMultiTenant.API.Models.Produtos;
using MarketMultiTenant.Application.DTOs;
using MarketMultiTenant.Application.DTOs.Common;

namespace MarketMultiTenant.API.Mappers
{
    public static class ProdutoMapper
    {
        public static ProdutoResponse ToApiResponse(this ProdutoDto dto)
        {
            return new ProdutoResponse
            {
                Id = dto.Id,
                Nome = dto.Nome,
                Descricao = dto.Descricao,
                Preco = dto.Preco,
                EstoqueAtual = dto.EstoqueAtual,
                Categoria = dto.Categoria,
                DataCriacao = dto.DataCriacao
            };
        }

        public static IEnumerable<ProdutoResponse> ToApiResponse(this IEnumerable<ProdutoDto> dtos)
        {
            return dtos.Select(dto => dto.ToApiResponse());
        }

        public static Application.DTOs.CriarProdutoRequest ToDto(this Models.Produtos.CriarProdutoRequest request)
        {
            return new Application.DTOs.CriarProdutoRequest(
                request.Nome,
                request.Descricao,
                request.Preco,
                request.EstoqueAtual,
                request.Categoria
            );
        }

        public static Application.DTOs.AtualizarProdutoRequest ToDto(this Models.Produtos.AtualizarProdutoRequest request)
        {
            return new Application.DTOs.AtualizarProdutoRequest(
                request.Nome,
                request.Descricao,
                request.Preco,
                request.EstoqueAtual,
                request.Categoria
            );
        }

        public static Application.DTOs.AtualizarEstoqueRequest ToDto(this Models.Produtos.AtualizarEstoqueRequest request)
        {
            return new Application.DTOs.AtualizarEstoqueRequest(request.Quantidade);
        }

        public static PagedProdutosResponse ToApiResponse(this PagedResult<ProdutoDto> pagedResult)
        {
            return new PagedProdutosResponse
            {
                Data = pagedResult.Data.ToApiResponse(),
                PageNumber = pagedResult.PageNumber,
                PageSize = pagedResult.PageSize,
                TotalCount = pagedResult.TotalCount
            };
        }
    }
}