using MarketMultiTenant.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MarketMultiTenant.Infrastructure.Data.Configurations;

public class ItemPedidoConfiguration : BaseEntityConfiguration<ItemPedido>
{
    public ItemPedidoConfiguration(string schemaName) : base("order_items", schemaName)
    {
    }

    public override void Configure(EntityTypeBuilder<ItemPedido> builder)
    {
        base.Configure(builder);

        builder.Property(i => i.PedidoId)
            .HasColumnName("order_id")
            .IsRequired();

        builder.Property(i => i.ProdutoId)
            .HasColumnName("product_id")
            .IsRequired();

        builder.Property(i => i.Quantidade)
            .HasColumnName("quantity")
            .IsRequired();

        builder.Property(i => i.PrecoUnitario)
            .HasColumnName("unit_price")
            .HasPrecision(10, 2)
            .IsRequired();

        builder.Property(i => i.Subtotal)
            .HasColumnName("subtotal")
            .HasPrecision(10, 2)
            .IsRequired();

        builder.HasOne(i => i.Pedido)
            .WithMany(p => p.Itens)
            .HasForeignKey(i => i.PedidoId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(i => i.Produto)
            .WithMany()
            .HasForeignKey(i => i.ProdutoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(i => i.PedidoId)
            .HasDatabaseName("idx_itens_pedido");

        builder.HasIndex(i => i.ProdutoId)
            .HasDatabaseName("idx_itens_produto");
    }
}
