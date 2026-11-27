using ECommerceAPI.Dominio.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerceAPI.Infraestrutura.Persistencia.Mapeamento;

public sealed class ConfiguracaoRegistroAlteracoesAuditoria : IEntityTypeConfiguration<RegistroAlteracoesAuditoria>
{
    public void Configure(EntityTypeBuilder<RegistroAlteracoesAuditoria> builder)
    {
        builder.ToTable("auditorias");

        builder.HasKey(a => a.Id);
        builder.Property(a => a.Id)
            .HasColumnName("id")
            .ValueGeneratedOnAdd();

        builder.Property(a => a.DtCadastro)
            .HasColumnName("dt_cadastro")
            .HasDefaultValueSql("CURRENT_TIMESTAMP(6)")
            .IsRequired();

        builder.Property(a => a.NomeTabela)
            .HasColumnName("nome_tabela")
            .HasMaxLength(60)
            .IsRequired();

        builder.Property(a => a.RegistroId)
            .HasColumnName("registro_id")
            .IsRequired();

        builder.HasIndex(a => new { a.NomeTabela, a.RegistroId });

        builder.Property(a => a.DadosAlterados)
            .HasColumnName("dados_alterados")
            .HasColumnType("longtext")
            .IsRequired();

        builder.Property(a => a.UsuarioId)
            .HasColumnName("usuario_id")
            .IsRequired();

        builder.HasOne(a => a.Usuario)
            .WithMany()
            .HasForeignKey(a => a.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}