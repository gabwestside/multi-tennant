namespace MarketMultiTenant.Domain.Entities
{
    public class Cliente : BaseEntity
    {
        public string Nome { get; private set; }
        public string Email { get; private set; }
        public string Telefone { get; private set; }
        public string Cpf { get; private set; }
        public string Endereco { get; private set; }

        private readonly List<Pedido> _pedidos = new();
        public IReadOnlyCollection<Pedido> Pedidos => _pedidos.AsReadOnly();

        private Cliente() { } // Para EF Core

        public Cliente(string nome, string email, string telefone, string cpf, string endereco)
        {
            ValidarDados(nome, email, cpf);

            Nome = nome;
            Email = email;
            Telefone = telefone;
            Cpf = cpf;
            Endereco = endereco;
        }

        public void AtualizarInformacoes(string nome, string email, string telefone, string endereco)
        {
            ValidarDados(nome, email, Cpf);

            Nome = nome;
            Email = email;
            Telefone = telefone;
            Endereco = endereco;
        }

        public void AdicionarPedido(Pedido pedido)
        {
            if (pedido == null)
                throw new ArgumentNullException(nameof(pedido));

            _pedidos.Add(pedido);
        }

        private static void ValidarDados(string nome, string email, string cpf)
        {
            if (string.IsNullOrWhiteSpace(nome))
                throw new ArgumentException("Nome é obrigatório", nameof(nome));

            if (string.IsNullOrWhiteSpace(email) || !email.Contains("@"))
                throw new ArgumentException("Email inválido", nameof(email));

            if (string.IsNullOrWhiteSpace(cpf) || cpf.Length != 11)
                throw new ArgumentException("CPF inválido", nameof(cpf));
        }
    }
}
