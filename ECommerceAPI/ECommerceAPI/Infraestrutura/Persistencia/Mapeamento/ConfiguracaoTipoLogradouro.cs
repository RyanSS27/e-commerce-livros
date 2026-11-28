using ECommerceAPI.Dominio.Entities.Enderecos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerceAPI.Infraestrutura.Persistencia.Mapeamento;

public sealed class ConfiguracaoTipoLogradouro : IEntityTypeConfiguration<TipoLogradouro>
{
    public void Configure(EntityTypeBuilder<TipoLogradouro> builder)
    {
        builder.ToTable("tipos_logradouro");

        builder.HasKey(t => t.Id);
        builder.Property(t => t.Id)
            .HasColumnName("id")
            .ValueGeneratedNever();

        builder.Property(t => t.Nome)
            .HasColumnName("nome")
            .HasMaxLength(40)
            .IsRequired();
    }
}