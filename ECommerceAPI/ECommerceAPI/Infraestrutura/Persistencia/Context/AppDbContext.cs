using ECommerceAPI.Dominio.Entities;
using ECommerceAPI.Dominio.Entities.Contatos;
using ECommerceAPI.Dominio.Entities.Enderecos;
using Microsoft.EntityFrameworkCore;

namespace ECommerceAPI.Infraestrutura.Persistencia.Context;

public sealed class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Fornecedor> Fornecedores { get { return Set<Fornecedor>(); } }
    public DbSet<HistoricoStatus> HistoricosStatus { get { return Set<HistoricoStatus>(); } }
    public DbSet<RegistroAlteracoesAuditoria> Auditorias { get { return Set<RegistroAlteracoesAuditoria>(); } }
    public DbSet<Usuario> Usuarios { get { return Set<Usuario>(); } }
    public DbSet<Categoria> Categorias { get { return Set<Categoria>(); } }
    public DbSet<Estado> Estados { get { return Set<Estado>(); } }
    public DbSet<Pais> Paises { get { return Set<Pais>(); } }
    public DbSet<TipoLogradouro> TiposLogradouro { get { return Set<TipoLogradouro>(); } }
    public DbSet<TipoTelefone> TiposTelefone { get { return Set<TipoTelefone>(); } }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}