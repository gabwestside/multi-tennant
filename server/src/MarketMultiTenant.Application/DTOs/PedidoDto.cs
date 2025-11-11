namespace MarketMultiTenant.Application.DTOs
{
    public record PedidoDto(
        Guid Id,
        Guid ClienteId,
        string NomeCliente,
        decimal ValorTotal,
        string Status,
        DateTime DataCriacao,
        IEnumerable<ItemPedidoDto> Itens
    );

    public record PedidoResumoDto(
        Guid Id,
        decimal ValorTotal,
        string Status,
        DateTime DataCriacao
    );

    public record ItemPedidoDto(
        Guid Id,
        Guid ProdutoId,
        string NomeProduto,
        int Quantidade,
        decimal PrecoUnitario,
        decimal Subtotal
    );

    public record CriarPedidoRequest(
        Guid ClienteId,
        IEnumerable<ItemPedidoRequest> Itens
    );

    public record ItemPedidoRequest(
        Guid ProdutoId,
        int Quantidade
    );
}
