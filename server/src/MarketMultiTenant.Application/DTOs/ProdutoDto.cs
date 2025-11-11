namespace MarketMultiTenant.Application.DTOs
{
    public record ProdutoDto(
        Guid Id,
        string Nome,
        string Descricao,
        decimal Preco,
        int EstoqueAtual,
        string Categoria,
        DateTime DataCriacao
    );

    public record CriarProdutoRequest(
        string Nome,
        string Descricao,
        decimal Preco,
        int EstoqueAtual,
        string Categoria
    );

    public record AtualizarProdutoRequest(
        string Nome,
        string Descricao,
        decimal Preco,
        int EstoqueAtual,
        string Categoria
    );

    public record AtualizarEstoqueRequest(int Quantidade);
}
