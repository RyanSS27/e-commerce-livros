using ECommerceAPI.Aplicacao.Dtos;
using ECommerceAPI.Dominio.Entities;
using ECommerceAPI.Infraestrutura.Persistencia.Context;
using Microsoft.EntityFrameworkCore;

namespace ECommerceAPI.Infraestrutura.Persistencia.Daos;

public sealed class AuditoriaDao : DaoBase<RegistroAlteracoesAuditoria>
{
    public AuditoriaDao(AppDbContext context) : base(context)
    {
    }

    public override async Task<List<RegistroAlteracoesAuditoria>> ConsultarAsync(Filtro filtro)
    {
        return await Context.Auditorias
            .AsNoTracking()
            .OrderByDescending(a => a.DtCadastro)
            .ToListAsync();
    }
}