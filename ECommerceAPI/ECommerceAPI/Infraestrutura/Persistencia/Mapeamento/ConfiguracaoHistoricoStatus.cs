using ECommerceAPI.Dominio.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerceAPI.Infraestrutura.Persistencia.Mapeamento;

public sealed class ConfiguracaoHistoricoStatus : IEntityTypeConfiguration<HistoricoStatus>
{
    public void Configure(EntityTypeBuilder<HistoricoStatus> builder)
    {
        builder.ToTable("historicos_status");

        builder.HasKey(h => h.Id);
        builder.Property(h => h.Id)
            .HasColumnName("id")
            .ValueGeneratedOnAdd();

        builder.Property(h => h.DtCadastro)
            .HasColumnName("dt_cadastro")
            .HasDefaultValueSql("CURRENT_TIMESTAMP(6)")
            .IsRequired();

        builder.Property(h => h.FornecedorId)
            .HasColumnName("fornecedor_id")
            .IsRequired();

        builder.Property(h => h.TipoEvento)
            .HasColumnName("tipo_evento")
            .HasConversion<int>()
            .IsRequired();

        builder.Property(h => h.CategoriaId)
            .HasColumnName("categoria_id")
            .IsRequired();

        builder.HasOne(h => h.Categoria)
            .WithMany()
            .HasForeignKey(h => h.CategoriaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(h => h.Justificativa)
            .HasColumnName("justificativa")
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(h => h.UsuarioId)
            .HasColumnName("usuario_id")
            .IsRequired();

        builder.HasOne(h => h.Usuario)
            .WithMany()
            .HasForeignKey(h => h.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}