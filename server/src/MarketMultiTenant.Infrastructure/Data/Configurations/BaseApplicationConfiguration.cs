using MarketMultiTenant.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace MarketMultiTenant.Infrastructure.Data.Configurations
{
    public class BaseApplicationConfiguration<T> : IEntityTypeConfiguration<T> where T : class, IBaseApplication
    {
        protected string _tableName { get; }

        public BaseApplicationConfiguration(string tableName)
        {
            _tableName = tableName;
        }

        public virtual void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<T> builder)
        {
            builder.ToTable(_tableName);

            builder.HasKey(r => r.Id);

            builder.Property(rc => rc.Id).HasColumnName("id");

            builder.Property(r => r.Id)
                .HasColumnName("id")
                .UseIdentityAlwaysColumn()
                .ValueGeneratedOnAdd()
                .Metadata.SetBeforeSaveBehavior(Microsoft.EntityFrameworkCore.Metadata.PropertySaveBehavior.Ignore);

            builder.Property(rc => rc.Identifier)
                .HasColumnName("identifier")
                .IsRequired()
                .HasDefaultValueSql("gen_random_uuid()");

            builder.Property(rc => rc.DataCriacao)
                .HasColumnName("created_at")
                .HasDefaultValueSql("NOW()");

            builder.Property(rc => rc.DataAtualizacao)
                .HasColumnName("updated_at")
                .HasDefaultValueSql("NOW()");

            builder.HasIndex(u => u.Identifier)
                .IsUnique()
                .HasDatabaseName($"idx_{_tableName}_identifier");
        }
    }
}
