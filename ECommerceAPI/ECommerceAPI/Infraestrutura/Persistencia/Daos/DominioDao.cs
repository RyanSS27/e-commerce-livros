using ECommerceAPI.Aplicacao.Dtos;
using ECommerceAPI.Dominio.Comum;
using ECommerceAPI.Infraestrutura.Persistencia.Context;
using Microsoft.EntityFrameworkCore;

namespace ECommerceAPI.Infraestrutura.Persistencia.Daos;

// A mesma que serve para: EstadoDao, PaisDao, CategoriaDao, TipoLogradouroDao, TipoTelefoneDao, UsuarioDao
public sealed class DominioDao<T> : DaoBase<T> where T : EntidadeDominio
{
    public DominioDao(AppDbContext context) : base(context)
    {
    }

    public override async Task<List<T>> ConsultarAsync(Filtro filtro)
    {
        return await Context.Set<T>()
            .AsNoTracking()
            .OrderBy(d => d.Id)
            .ToListAsync();
    }
}