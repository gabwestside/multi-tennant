using MarketMultiTenant.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MarketMultiTenant.Infrastructure.Data.Configurations;

public abstract class BaseEntityConfiguration<T> : IEntityTypeConfiguration<T> where T : BaseEntity
{
    protected string _tableName { get; }
    protected string? _schemaName { get; }

    public BaseEntityConfiguration(string tableName, string? schemaName = null)
    {
        _tableName = tableName;
        _schemaName = schemaName;
    }

    public virtual void Configure(EntityTypeBuilder<T> builder)
    {
        if (string.IsNullOrEmpty(_schemaName))
        {
            builder.ToTable(_tableName);
        }
        else
        {
            builder.ToTable(_tableName, _schemaName);
        }

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Id)
            .HasColumnName("id")
            .UseIdentityAlwaysColumn()
            .ValueGeneratedOnAdd()
            .Metadata.SetBeforeSaveBehavior(PropertySaveBehavior.Ignore);

        builder.Property(e => e.Identifier)
            .HasColumnName("identifier")
            .IsRequired();

        builder.Property(e => e.DataCriacao)
            .HasColumnName("created_at")
            .IsRequired()
            .HasDefaultValueSql("NOW()");

        builder.Property(e => e.DataAtualizacao)
            .HasColumnName("updated_at")
            .HasDefaultValueSql("NOW()");

        if (string.IsNullOrEmpty(_schemaName))
        {
            builder.HasIndex(u => u.Identifier)
                .IsUnique()
                .HasDatabaseName($"idx_{_tableName}_identifier");
        }
        else
        {
            builder.HasIndex(u => u.Identifier)
                .IsUnique()
                .HasDatabaseName($"idx_{_schemaName}_{_tableName}_identifier");
        }
    }
}