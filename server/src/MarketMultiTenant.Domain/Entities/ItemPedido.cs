namespace MarketMultiTenant.Domain.Entities
{
    public class ItemPedido : BaseEntity
    {
        public long PedidoId { get; private set; }
        public Pedido Pedido { get; private set; }
        public long ProdutoId { get; private set; }
        public Produto Produto { get; private set; }
        public int Quantidade { get; private set; }
        public decimal PrecoUnitario { get; private set; }
        public decimal Subtotal { get; private set; }

        private ItemPedido() { } // Para EF Core

        public ItemPedido(long produtoId, int quantidade, decimal precoUnitario)
        {
            if (produtoId <= 0)
                throw new ArgumentException("ProdutoId inválido", nameof(produtoId));

            if (quantidade <= 0)
                throw new ArgumentException("Quantidade deve ser maior que zero", nameof(quantidade));

            if (precoUnitario <= 0)
                throw new ArgumentException("Preço unitário deve ser maior que zero", nameof(precoUnitario));

            ProdutoId = produtoId;
            Quantidade = quantidade;
            PrecoUnitario = precoUnitario;
            CalcularSubtotal();
        }

        public void AtualizarQuantidade(int novaQuantidade)
        {
            if (novaQuantidade <= 0)
                throw new ArgumentException("Quantidade deve ser maior que zero", nameof(novaQuantidade));

            Quantidade = novaQuantidade;
            CalcularSubtotal();
        }

        private void CalcularSubtotal()
        {
            Subtotal = PrecoUnitario * Quantidade;
        }
    }
}
