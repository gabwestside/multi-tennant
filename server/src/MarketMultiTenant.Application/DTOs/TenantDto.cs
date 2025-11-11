namespace MarketMultiTenant.Application.DTOs
{
    public record TenantDto(
        Guid Id,
        string TenantIdentifier,
        string Nome,
        string SchemaName,
        bool Ativo,
        DateTime DataCriacao
    );

    public record CriarTenantRequest(
        string TenantIdentificador,
        string Nome
    );
}
