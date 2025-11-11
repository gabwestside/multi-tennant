using MarketMultiTenant.API.Models.Pedidos;
using MarketMultiTenant.Application.DTOs;
using MarketMultiTenant.Application.DTOs.Common;

namespace MarketMultiTenant.API.Mappers
{
    public static class PedidoMapper
    {
        public static PedidoResponse ToApiResponse(this PedidoDto dto)
        {
            return new PedidoResponse
            {
                Id = dto.Id,
                ClienteId = dto.ClienteId,
                NomeCliente = dto.NomeCliente,
                ValorTotal = dto.ValorTotal,
                Status = dto.Status,
                DataCriacao = dto.DataCriacao,
                Itens = dto.Itens.Select(i => new ItemPedidoResponse
                {
                    Id = i.Id,
                    ProdutoId = i.ProdutoId,
                    NomeProduto = i.NomeProduto,
                    Quantidade = i.Quantidade,
                    PrecoUnitario = i.PrecoUnitario,
                    Subtotal = i.Subtotal
                })
            };
        }

        public static IEnumerable<PedidoResponse> ToApiResponse(this IEnumerable<PedidoDto> dtos)
        {
            return dtos.Select(dto => dto.ToApiResponse());
        }

        public static Application.DTOs.CriarPedidoRequest ToDto(this Models.Pedidos.CriarPedidoRequest request)
        {
            return new Application.DTOs.CriarPedidoRequest(
                request.ClienteId,
                request.Itens.Select(i => new Application.DTOs.ItemPedidoRequest(
                    i.ProdutoId,
                    i.Quantidade
                ))
            );
        }

        public static PagedPedidosResponse ToApiResponse(this PagedResult<PedidoDto> pagedResult)
        {
            return new PagedPedidosResponse
            {
                Data = pagedResult.Data.ToApiResponse(),
                PageNumber = pagedResult.PageNumber,
                PageSize = pagedResult.PageSize,
                TotalCount = pagedResult.TotalCount
            };
        }
    }
}