using MarketMultiTenant.API.Models.Clientes;
using MarketMultiTenant.Application.DTOs;
using MarketMultiTenant.Application.DTOs.Common;

namespace MarketMultiTenant.API.Mappers
{
    public static class ClienteMapper
    {
        public static ClienteResponse ToApiResponse(this ClienteDto dto)
        {
            return new ClienteResponse
            {
                Id = dto.Id,
                Nome = dto.Nome,
                Email = dto.Email,
                Telefone = dto.Telefone,
                Cpf = dto.Cpf,
                Endereco = dto.Endereco,
                DataCriacao = dto.DataCriacao
            };
        }

        public static IEnumerable<ClienteResponse> ToApiResponse(this IEnumerable<ClienteDto> dtos)
        {
            return dtos.Select(dto => dto.ToApiResponse());
        }

        public static ClienteComPedidosResponse ToApiResponse(this ClienteComPedidosDto dto)
        {
            return new ClienteComPedidosResponse
            {
                Id = dto.Id,
                Nome = dto.Nome,
                Email = dto.Email,
                Telefone = dto.Telefone,
                Cpf = dto.Cpf,
                Endereco = dto.Endereco,
                DataCriacao = dto.DataCriacao,
                Pedidos = dto.Pedidos.Select(p => new PedidoResumoResponse
                {
                    Id = p.Id,
                    ValorTotal = p.ValorTotal,
                    Status = p.Status,
                    DataCriacao = p.DataCriacao
                })
            };
        }

        public static Application.DTOs.CriarClienteRequest ToDto(this Models.Clientes.CriarClienteRequest request)
        {
            return new Application.DTOs.CriarClienteRequest(
                request.Nome,
                request.Email,
                request.Telefone,
                request.Cpf,
                request.Endereco
            );
        }

        public static Application.DTOs.AtualizarClienteRequest ToDto(this Models.Clientes.AtualizarClienteRequest request)
        {
            return new Application.DTOs.AtualizarClienteRequest(
                request.Nome,
                request.Email,
                request.Telefone,
                request.Endereco
            );
        }

        public static PagedClientesResponse ToApiResponse(this PagedResult<ClienteDto> pagedResult)
        {
            return new PagedClientesResponse
            {
                Data = pagedResult.Data.ToApiResponse(),
                PageNumber = pagedResult.PageNumber,
                PageSize = pagedResult.PageSize,
                TotalCount = pagedResult.TotalCount
            };
        }
    }
}