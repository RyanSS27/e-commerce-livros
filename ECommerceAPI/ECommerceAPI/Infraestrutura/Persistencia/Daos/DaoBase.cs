using ECommerceAPI.Aplicacao.Dtos;
using ECommerceAPI.Aplicacao.Interfaces;
using ECommerceAPI.Dominio.Comum;
using ECommerceAPI.Infraestrutura.Persistencia.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace ECommerceAPI.Infraestrutura.Persistencia.Daos;

public abstract class DaoBase<T> : IDAO<T> where T : EntidadeDominio
{
    protected readonly AppDbContext Context;
    private IDbContextTransaction? _transacaoAtual;

    protected DaoBase(AppDbContext context)
    {
        Context = context;
    }

    public virtual async Task SalvarAsync(T entidade)
    {
        await Context.Set<T>().AddAsync(entidade);
        await Context.SaveChangesAsync();
    }

    public virtual async Task AlterarAsync(T entidade)
    {
        if (Context.Entry(entidade).State == EntityState.Detached)
        {
            Context.Set<T>().Update(entidade);
        }

        await Context.SaveChangesAsync();
    }

    public virtual async Task<T?> ObterPorIdAsync(int id)
    {
        return await Context.Set<T>().FirstOrDefaultAsync(e => e.Id == id);
    }

    public abstract Task<List<T>> ConsultarAsync(Filtro filtro);

    public async Task IniciarTransacaoAsync()
    {
        if (Context.Database.CurrentTransaction is null)
        {
            _transacaoAtual = await Context.Database.BeginTransactionAsync();
        }
    }

    public async Task ConfirmarTransacaoAsync()
    {
        if (_transacaoAtual is not null)
        {
            await _transacaoAtual.CommitAsync();
            await _transacaoAtual.DisposeAsync();
            _transacaoAtual = null;
        }
    }

    public async Task DesfazerTransacaoAsync()
    {
        if (_transacaoAtual is not null)
        {
            await _transacaoAtual.RollbackAsync();
            await _transacaoAtual.DisposeAsync();
            _transacaoAtual = null;
        }
    }
}