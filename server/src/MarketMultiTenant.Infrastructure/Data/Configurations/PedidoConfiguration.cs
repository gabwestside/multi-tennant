using MarketMultiTenant.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MarketMultiTenant.Infrastructure.Data.Configurations
{
    public class PedidoConfiguration : BaseEntityConfiguration<Pedido>
    {
        public PedidoConfiguration(string schemaName) : base("orders", schemaName)
        {
        }

        public override void Configure(EntityTypeBuilder<Pedido> builder)
        {
            base.Configure(builder);

            builder.Property(p => p.ClienteId)
                    .HasColumnName("customer_id")
                    .IsRequired();

            builder.Property(p => p.DataPedido)
                .HasColumnName("order_date")
                .HasColumnType("timestamp with time zone")
                .IsRequired();

            builder.Property(p => p.ValorTotal)
                .HasColumnName("total_value")
                .HasPrecision(10, 2)
                .IsRequired();

            builder.Property(p => p.Status)
                .HasColumnName("status")
                .HasConversion<int>()
                .IsRequired();

            builder.HasOne(p => p.Cliente)
                .WithMany(c => c.Pedidos)
                .HasForeignKey(p => p.ClienteId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(p => p.Itens)
                .WithOne(i => i.Pedido)
                .HasForeignKey(i => i.PedidoId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(p => p.ClienteId)
                .HasDatabaseName("idx_pedidos_cliente");

            builder.HasIndex(p => p.Status)
                .HasDatabaseName("idx_pedidos_status");

            builder.HasIndex(p => p.DataCriacao)
                .HasDatabaseName("idx_pedidos_data");
        }
    }
}
