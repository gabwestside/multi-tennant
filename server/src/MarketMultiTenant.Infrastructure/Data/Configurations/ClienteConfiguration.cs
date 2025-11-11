using MarketMultiTenant.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MarketMultiTenant.Infrastructure.Data.Configurations
{
    public class ClienteConfiguration : BaseEntityConfiguration<Cliente>
    {
        public ClienteConfiguration(string schemaName) : base("customers", schemaName)
        {
        }

        public override void Configure(EntityTypeBuilder<Cliente> builder)
        {
            base.Configure(builder);

            builder.Property(c => c.Nome)
                    .HasColumnName("name")
                    .IsRequired()
                    .HasMaxLength(200);

            builder.Property(c => c.Email)
                .HasColumnName("email")
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(c => c.Telefone)
                .HasColumnName("phone")
                .HasMaxLength(20);

            builder.Property(c => c.Cpf)
                .HasColumnName("tax_id")
                .IsRequired()
                .HasMaxLength(11);

            builder.Property(c => c.Endereco)
                .HasColumnName("address")
                .HasMaxLength(500);

            builder.HasIndex(c => c.Email)
                .IsUnique()
                .HasDatabaseName("idx_clientes_email");

            builder.HasIndex(c => c.Cpf)
                .IsUnique()
                .HasDatabaseName("idx_clientes_cpf");

            builder.HasIndex(e => e.Identifier)
                .IsUnique();

            builder.HasMany(c => c.Pedidos)
                .WithOne(p => p.Cliente)
                .HasForeignKey(p => p.ClienteId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
