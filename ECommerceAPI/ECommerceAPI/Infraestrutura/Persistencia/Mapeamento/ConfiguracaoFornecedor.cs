using ECommerceAPI.Dominio.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerceAPI.Infraestrutura.Persistencia.Mapeamento;

public sealed class ConfiguracaoFornecedor : IEntityTypeConfiguration<Fornecedor>
{
    public void Configure(EntityTypeBuilder<Fornecedor> builder)
    {
        builder.ToTable("fornecedores");

        builder.HasKey(f => f.Id);
        builder.Property(f => f.Id)
            .HasColumnName("id")
            .ValueGeneratedOnAdd();

        builder.Property(f => f.DtCadastro)
            .HasColumnName("dt_cadastro")
            .HasDefaultValueSql("CURRENT_TIMESTAMP(6)")
            .IsRequired();

        builder.Property(f => f.RazaoSocial)
            .HasColumnName("razao_social")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(f => f.NomeFantasia)
            .HasColumnName("nome_fantasia")
            .HasMaxLength(60)
            .IsRequired();

        builder.Property(f => f.Cnpj)
            .HasColumnName("cnpj")
            .HasMaxLength(14)
            .IsRequired();

        builder.HasIndex(f => f.Cnpj)
            .IsUnique();

        builder.Property(f => f.Email)
            .HasColumnName("email")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(f => f.StatusAtual)
            .HasColumnName("status_atual")
            .HasConversion<int>()
            .IsRequired();

        builder.HasIndex(f => f.StatusAtual);

        builder.Ignore(f => f.MovimentacaoPendente);

        builder.OwnsOne(f => f.Endereco, end =>
        {
            end.Property(e => e.TipoLogradouroId)
                .HasColumnName("tipo_logradouro_id")
                .IsRequired();

            end.HasOne(e => e.TipoLogradouro)
                .WithMany()
                .HasForeignKey(e => e.TipoLogradouroId)
                .OnDelete(DeleteBehavior.Restrict);

            end.Property(e => e.Logradouro)
                .HasColumnName("logradouro")
                .HasMaxLength(100)
                .IsRequired();

            end.Property(e => e.Numero)
                .HasColumnName("numero")
                .HasMaxLength(10)
                .IsRequired();

            end.Property(e => e.Complemento)
                .HasColumnName("complemento")
                .HasMaxLength(60);

            end.Property(e => e.Bairro)
                .HasColumnName("bairro")
                .HasMaxLength(60)
                .IsRequired();

            end.Property(e => e.Cep)
                .HasColumnName("cep")
                .HasMaxLength(8)
                .IsRequired();

            end.Property(e => e.Cidade)
                .HasColumnName("cidade")
                .HasMaxLength(60)
                .IsRequired();

            end.HasIndex(e => e.Cidade);

            end.Property(e => e.EstadoId)
                .HasColumnName("estado_id")
                .IsRequired();

            end.HasIndex(e => e.EstadoId);

            end.HasOne(e => e.Estado)
                .WithMany()
                .HasForeignKey(e => e.EstadoId)
                .OnDelete(DeleteBehavior.Restrict);

            end.Property(e => e.PaisId)
                .HasColumnName("pais_id")
                .IsRequired();

            end.HasOne(e => e.Pais)
                .WithMany()
                .HasForeignKey(e => e.PaisId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.OwnsMany(f => f.Telefones, tel =>
        {
            tel.ToTable("fornecedor_telefones");
            tel.WithOwner().HasForeignKey("fornecedor_id");

            tel.Property<int>("Id")
                .HasColumnName("id")
                .ValueGeneratedOnAdd();
            tel.HasKey("Id");

            tel.Property(t => t.TipoTelefoneId)
                .HasColumnName("tipo_telefone_id")
                .IsRequired();

            tel.HasOne(t => t.TipoTelefone)
                .WithMany()
                .HasForeignKey(t => t.TipoTelefoneId)
                .OnDelete(DeleteBehavior.Restrict);

            tel.Property(t => t.Ddd)
                .HasColumnName("ddd")
                .HasMaxLength(2)
                .IsRequired();

            tel.Property(t => t.Numero)
                .HasColumnName("numero")
                .HasMaxLength(9)
                .IsRequired();
        });

        builder.Navigation(f => f.Telefones)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasMany(f => f.HistoricosStatus)
            .WithOne()
            .HasForeignKey(h => h.FornecedorId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(f => f.HistoricosStatus)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}