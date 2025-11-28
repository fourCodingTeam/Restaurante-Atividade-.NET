using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Restaurante.Domain.Entities;

namespace Restaurante.Infrastructure.Config;

public class PratoConfiguration : IEntityTypeConfiguration<Prato>
{
    public void Configure(EntityTypeBuilder<Prato> builder)
    {
        builder.ToTable("Pratos");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Nome)
            .HasMaxLength(120)
            .IsRequired();

        builder.Property(p => p.Preco)
            .HasColumnType("decimal(10,2)")
            .IsRequired();

        builder.Property(p => p.CategoriaId)
            .IsRequired();
    }
}
