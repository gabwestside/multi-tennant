namespace MarketMultiTenant.Domain.Entities
{
    public class Tenant : BaseEntity
    {
        public string TenantIdentifier { get; private set; }
        public string Nome { get; private set; }
        public string SchemaName { get; private set; }
        public bool Ativo { get; private set; }

        private Tenant() { } // Para EF Core

        public Tenant(string identificador, string nome)
        {
            ValidarDados(identificador, nome);

            TenantIdentifier = identificador;
            Nome = nome;
            SchemaName = GerarSchemaName(identificador);
            Ativo = true;
        }

        public void Ativar() => Ativo = true;
        public void Desativar() => Ativo = false;

        public void AtualizarNome(string novoNome)
        {
            if (string.IsNullOrWhiteSpace(novoNome))
                throw new ArgumentException("Nome é obrigatório", nameof(novoNome));

            Nome = novoNome;
        }

        private static void ValidarDados(string identificador, string nome)
        {
            if (string.IsNullOrWhiteSpace(identificador))
                throw new ArgumentException("Identificador é obrigatório", nameof(identificador));

            if (string.IsNullOrWhiteSpace(nome))
                throw new ArgumentException("Nome é obrigatório", nameof(nome));
        }

        private static string GerarSchemaName(string identificador)
        {
            return $"sm_{identificador.Replace("-", "_").ToLower()}";
        }
    }
}
