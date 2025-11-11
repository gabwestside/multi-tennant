namespace MarketMultiTenant.Domain.Entities
{
    public interface IBaseApplication
    {
        public long Id { get; set; }
        public Guid Identifier { get; set; }
        public DateTime DataCriacao { get; set; }
        public DateTime? DataAtualizacao { get; set; }
    }
}
