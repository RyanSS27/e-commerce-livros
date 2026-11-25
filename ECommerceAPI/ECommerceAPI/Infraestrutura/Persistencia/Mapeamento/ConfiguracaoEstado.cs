using ECommerceAPI.Dominio.Entities.Enderecos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerceAPI.Infraestrutura.Persistencia.Mapeamento;

public sealed class ConfiguracaoEstado : IEntityTypeConfiguration<Estado>
{
    public void Configure(EntityTypeBuilder<Estado> builder)
    {
        builder.ToTable("estados");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id)
            .HasColumnName("id")
            .ValueGeneratedNever();

        builder.Property(e => e.Nome)
            .HasColumnName("nome")
            .HasMaxLength(60)
            .IsRequired();

        builder.Property(e => e.Uf)
            .HasColumnName("uf")
            .HasMaxLength(2)
            .IsRequired();

        builder.Property(e => e.PaisId)
            .HasColumnName("pais_id")
            .IsRequired();

        builder.HasOne(e => e.Pais)
            .WithMany()
            .HasForeignKey(e => e.PaisId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}