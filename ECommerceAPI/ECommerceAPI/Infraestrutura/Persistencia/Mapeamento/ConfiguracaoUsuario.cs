using ECommerceAPI.Dominio.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace ECommerceAPI.Infraestrutura.Persistencia.Mapeamento;

public sealed class ConfiguracaoUsuario : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.ToTable("usuarios");

        builder.HasKey(u => u.Id);
        builder.Property(u => u.Id)
            .HasColumnName("id")
            .ValueGeneratedOnAdd();

        builder.Property(u => u.DtCadastro)
            .HasColumnName("dt_cadastro")
            .HasDefaultValueSql("CURRENT_TIMESTAMP(6)")
            .IsRequired();

        builder.Property(u => u.Nome)
            .HasColumnName("nome")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(u => u.Email)
            .HasColumnName("email")
            .HasMaxLength(100)
            .IsRequired();

        builder.HasIndex(u => u.Email)
            .IsUnique();

        builder.Property(u => u.Perfil)
            .HasColumnName("perfil")
            .HasMaxLength(50)
            .IsRequired();

        var permissoesConverter = new ValueConverter<IReadOnlyList<string>, string>(
            v => ConverterPermissoesParaBanco(v),
            v => ConverterPermissoesParaAplicacao(v));

        var permissoesComparer = new ValueComparer<IReadOnlyList<string>>(
            (c1, c2) => CompararPermissoes(c1, c2),
            c => GerarHashPermissoes(c),
            c => ClonarPermissoes(c));

        builder.Property(u => u.Permissoes)
            .HasColumnName("permissoes")
            .HasMaxLength(500)
            .HasConversion(permissoesConverter, permissoesComparer)
            .IsRequired();
    }

    private static string ConverterPermissoesParaBanco(IReadOnlyList<string> permissoes)
    {
        return string.Join(',', permissoes);
    }

    private static IReadOnlyList<string> ConverterPermissoesParaAplicacao(string valor)
    {
        return valor.Split(',', StringSplitOptions.RemoveEmptyEntries);
    }

    private static bool CompararPermissoes(IReadOnlyList<string>? c1, IReadOnlyList<string>? c2)
    {
        if (ReferenceEquals(c1, c2))
        {
            return true;
        }

        if (c1 is null || c2 is null)
        {
            return false;
        }

        return c1.SequenceEqual(c2);
    }

    private static int GerarHashPermissoes(IReadOnlyList<string> permissoes)
    {
        int hash = 0;
        foreach (string permissao in permissoes)
        {
            hash = HashCode.Combine(hash, permissao.GetHashCode());
        }
        return hash;
    }

    private static IReadOnlyList<string> ClonarPermissoes(IReadOnlyList<string> permissoes)
    {
        return permissoes.ToList();
    }
}