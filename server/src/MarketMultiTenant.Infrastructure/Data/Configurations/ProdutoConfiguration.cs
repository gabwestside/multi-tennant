using MarketMultiTenant.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MarketMultiTenant.Infrastructure.Data.Configurations
{
    public class ProdutoConfiguration : BaseEntityConfiguration<Produto>
    {
        public ProdutoConfiguration(string schemaName) : base("products", schemaName)
        {
        }

        public ProdutoConfiguration(string tableName, string? schemaName = null) : base(tableName, schemaName)
        {
        }

        public override void Configure(EntityTypeBuilder<Produto> builder)
        {
            base.Configure(builder);

            // Add specific properties if needed
            builder.Property(p => p.Nome)
                .HasColumnName("name")
                .IsRequired();

            builder.Property(p => p.Descricao)
                .HasColumnName("description");

            builder.Property(p => p.Preco)
                .HasColumnName("price")
                .HasPrecision(10, 2)
                .IsRequired();

            builder.Property(p => p.EstoqueAtual)
                .HasColumnName("current_stock")
                .IsRequired();

            builder.Property(p => p.Categoria)
                .HasColumnName("category")
                .IsRequired();
        }
    }
}
