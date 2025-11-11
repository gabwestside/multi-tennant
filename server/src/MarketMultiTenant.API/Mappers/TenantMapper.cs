using MarketMultiTenant.API.Models.Tenants;
using MarketMultiTenant.Application.DTOs;

namespace MarketMultiTenant.API.Mappers
{
    public static class TenantMapper
    {
        public static TenantResponse ToApiResponse(this TenantDto dto)
        {
            return new TenantResponse
            {
                Id = dto.Id,
                TenantIdentificador = dto.TenantIdentifier,
                Nome = dto.Nome,
                SchemaName = dto.SchemaName,
                Ativo = dto.Ativo,
                DataCriacao = dto.DataCriacao
            };
        }

        public static IEnumerable<TenantResponse> ToApiResponse(this IEnumerable<TenantDto> dtos)
        {
            return dtos.Select(dto => dto.ToApiResponse());
        }

        public static Application.DTOs.CriarTenantRequest ToDto(this Models.Tenants.CriarTenantRequest request)
        {
            return new Application.DTOs.CriarTenantRequest(
                request.Identificador,
                request.Nome
            );
        }
    }
}