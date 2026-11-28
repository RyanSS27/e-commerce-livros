using ECommerceAPI.Dominio.Entities.Contatos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerceAPI.Infraestrutura.Persistencia.Mapeamento;

public sealed class ConfiguracaoTipoTelefone : IEntityTypeConfiguration<TipoTelefone>
{
    public void Configure(EntityTypeBuilder<TipoTelefone> builder)
    {
        builder.ToTable("tipos_telefone");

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