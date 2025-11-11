using System.ComponentModel.DataAnnotations;

namespace MarketMultiTenant.Domain.Entities
{
    public abstract class BaseEntity
    {
        [Key]
        public long Id { get; protected set; }
        public Guid Identifier { get; protected set; }
        public DateTime DataCriacao { get; protected set; }
        public DateTime? DataAtualizacao { get; protected set; }

        protected BaseEntity()
        {
            Identifier = Guid.NewGuid();
            DataCriacao = DateTime.UtcNow;
        }

        public void AtualizarDataModificacao()
        {
            DataAtualizacao = DateTime.UtcNow;
        }
    }
}
