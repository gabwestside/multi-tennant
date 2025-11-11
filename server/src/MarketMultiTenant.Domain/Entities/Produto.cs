namespace MarketMultiTenant.Domain.Entities
{
    public class Produto : BaseEntity
    {
        public string Nome { get; private set; }
        public string Descricao { get; private set; }
        public decimal Preco { get; private set; }
        public int EstoqueAtual { get; private set; }
        public string Categoria { get; private set; }

        private Produto() { } // Para EF Core

        public Produto(string nome, string descricao, decimal preco, int estoqueAtual, string categoria)
        {
            ValidarDados(nome, preco, estoqueAtual);

            Nome = nome;
            Descricao = descricao;
            Preco = preco;
            EstoqueAtual = estoqueAtual;
            Categoria = categoria;
        }

        public void AtualizarEstoque(int quantidade)
        {
            if (EstoqueAtual + quantidade < 0)
                throw new InvalidOperationException("Estoque insuficiente");

            EstoqueAtual += quantidade;
        }

        public void AtualizarPreco(decimal novoPreco)
        {
            if (novoPreco <= 0)
                throw new ArgumentException("Preço deve ser maior que zero", nameof(novoPreco));

            Preco = novoPreco;
        }

        public void AtualizarInformacoes(string nome, string descricao, string categoria)
        {
            if (string.IsNullOrWhiteSpace(nome))
                throw new ArgumentException("Nome é obrigatório", nameof(nome));

            Nome = nome;
            Descricao = descricao;
            Categoria = categoria;
        }

        private static void ValidarDados(string nome, decimal preco, int estoque)
        {
            if (string.IsNullOrWhiteSpace(nome))
                throw new ArgumentException("Nome é obrigatório", nameof(nome));

            if (preco <= 0)
                throw new ArgumentException("Preço deve ser maior que zero", nameof(preco));

            if (estoque < 0)
                throw new ArgumentException("Estoque não pode ser negativo", nameof(estoque));
        }
    }
}
