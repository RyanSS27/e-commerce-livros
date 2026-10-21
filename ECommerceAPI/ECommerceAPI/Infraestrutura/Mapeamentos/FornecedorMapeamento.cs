using ECommerceAPI.Dominio.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerceAPI.Infraestrutura.Mapeamentos;

public class FornecedorMapeamento : IEntityTypeConfiguration<Fornecedor>
{
    public void Configure(EntityTypeBuilder<Fornecedor> builder)
    {
        // Define o nome da tabela no banco de dados
        builder.ToTable("FORNECEDOR");
        
        // Define a chave primária
        builder.HasKey(f => f.Id);

        // Mapeamento das propriedades primárias da raiz de agregação (Fornecedor)
        builder.Property(f => f.Codigo).HasColumnName("codigo").HasMaxLength(10).IsRequired();
        builder.Property(f => f.RazaoSocial).HasColumnName("razao_social").HasMaxLength(100).IsRequired();
        builder.Property(f => f.NomeFantasia).HasColumnName("nome_fantasia").HasMaxLength(60).IsRequired();
        builder.Property(f => f.Cnpj).HasColumnName("cnpj").HasMaxLength(14).IsRequired();
        builder.Property(f => f.Email).HasColumnName("email").HasMaxLength(100).IsRequired();
        builder.Property(f => f.IsAtivo).HasColumnName("is_ativo").IsRequired();

        // Mapeamento do Objeto de Valor Telefone (chumbando as colunas na tabela FORNECEDOR)
        builder.OwnsOne(f => f.Telefone, t =>
        {
            t.Property(p => p.Ddd).HasColumnName("telefone_ddd").HasMaxLength(2).IsRequired();
            t.Property(p => p.Numero).HasColumnName("telefone_numero").HasMaxLength(9).IsRequired();
            
            // Relacionamento com a tabela de dicionário TipoTelefone
            t.HasOne(p => p.Tipo).WithMany().HasForeignKey("TipoTelefoneId");
        });

        // Mapeamento do Objeto de Valor EnderecoFornecedor (chumbando as colunas na tabela FORNECEDOR)
        builder.OwnsOne(f => f.Endereco, e =>
        {
            e.Property(p => p.Cep).HasColumnName("endereco_cep").HasMaxLength(8).IsRequired();
            e.Property(p => p.Logradouro).HasColumnName("endereco_logradouro").HasMaxLength(100).IsRequired();
            e.Property(p => p.Numero).HasColumnName("endereco_numero").HasMaxLength(20).IsRequired();
            
            // Complemento não é IsRequired() pois é opcional
            e.Property(p => p.Complemento).HasColumnName("endereco_complemento").HasMaxLength(50);
            
            e.Property(p => p.Bairro).HasColumnName("endereco_bairro").HasMaxLength(60).IsRequired();
            e.Property(p => p.Cidade).HasColumnName("endereco_cidade").HasMaxLength(60).IsRequired();

            // Relacionamentos com as tabelas de domínio/dicionário auxiliares do Endereço
            e.HasOne(p => p.TipoLogradouro).WithMany().HasForeignKey("TipoLogradouroId");
            e.HasOne(p => p.Estado).WithMany().HasForeignKey("EstadoId");
            e.HasOne(p => p.Pais).WithMany().HasForeignKey("PaisId");
        });

        // Ensinando o EF Core a ler a lista privada de Históricos de Status (_historicosStatus)
        // O OnDelete(DeleteBehavior.Restrict) impede a exclusão em cascata por segurança
        builder.HasMany(f => f.HistoricosStatus)
               .WithOne()
               .HasForeignKey(h => h.FornecedorId)
               .OnDelete(DeleteBehavior.Restrict);

        // Libera o EF Core para ignorar o encapsulamento e injetar os dados diretamente no campo privado ao buscar no banco
        builder.Metadata.FindNavigation(nameof(Fornecedor.HistoricosStatus))!
               .SetPropertyAccessMode(PropertyAccessMode.Field);
    }
}