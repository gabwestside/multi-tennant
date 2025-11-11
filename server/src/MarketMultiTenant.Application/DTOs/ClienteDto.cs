namespace MarketMultiTenant.Application.DTOs
{
    public record ClienteDto(
        Guid Id,
        string Nome,
        string Email,
        string Telefone,
        string Cpf,
        string Endereco,
        DateTime DataCriacao
    );

    public record ClienteComPedidosDto(
        Guid Id,
        string Nome,
        string Email,
        string Telefone,
        string Cpf,
        string Endereco,
        DateTime DataCriacao,
        IEnumerable<PedidoResumoDto> Pedidos
    );

    public record CriarClienteRequest(
        string Nome,
        string Email,
        string Telefone,
        string Cpf,
        string Endereco
    );

    public record AtualizarClienteRequest(
        string Nome,
        string Email,
        string Telefone,
        string Endereco
    );
}
