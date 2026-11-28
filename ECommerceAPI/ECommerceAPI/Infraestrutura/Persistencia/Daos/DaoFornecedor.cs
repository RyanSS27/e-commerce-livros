using ECommerceAPI.Aplicacao.Dtos;
using ECommerceAPI.Dominio.Entities;
using ECommerceAPI.Infraestrutura.Persistencia.Context;
using Microsoft.EntityFrameworkCore;

namespace ECommerceAPI.Infraestrutura.Persistencia.Daos;

public sealed class FornecedorDao : DaoBase<Fornecedor>
{
    public FornecedorDao(AppDbContext context) : base(context)
    {
    }

    public override async Task<Fornecedor?> ObterPorIdAsync(int id)
    {
        return await Context.Fornecedores
            .Include(f => f.Endereco.TipoLogradouro)
            .Include(f => f.Endereco.Estado)
            .Include(f => f.Endereco.Pais)
            .Include(f => f.Telefones)
                .ThenInclude(t => t.TipoTelefone)
            .Include(f => f.HistoricosStatus)
                .ThenInclude(h => h.Categoria)
            .Include(f => f.HistoricosStatus)
                .ThenInclude(h => h.Usuario)
            .FirstOrDefaultAsync(f => f.Id == id);
    }

    public override async Task<List<Fornecedor>> ConsultarAsync(Filtro filtro)
    {
        IQueryable<Fornecedor> query = Context.Fornecedores
            .AsNoTracking()
            .Include(f => f.Endereco.TipoLogradouro)
            .Include(f => f.Endereco.Estado)
            .Include(f => f.Endereco.Pais)
            .Include(f => f.Telefones)
                .ThenInclude(t => t.TipoTelefone);

        if (filtro is FiltroFornecedor fFiltro)
        {
            if (fFiltro.Codigo.HasValue)
            {
                int codigo = fFiltro.Codigo.Value;
                query = query.Where(f => f.Id == codigo);
            }

            if (!string.IsNullOrWhiteSpace(fFiltro.RazaoSocial))
            {
                string razao = fFiltro.RazaoSocial.Trim();
                query = query.Where(f => EF.Functions.Like(f.RazaoSocial, $"%{razao}%"));
            }

            if (!string.IsNullOrWhiteSpace(fFiltro.NomeFantasia))
            {
                string fantasia = fFiltro.NomeFantasia.Trim();
                query = query.Where(f => EF.Functions.Like(f.NomeFantasia, $"%{fantasia}%"));
            }

            if (!string.IsNullOrWhiteSpace(fFiltro.Cnpj))
            {
                string cnpjDigitos = new string(fFiltro.Cnpj.Where(char.IsDigit).ToArray());
                if (cnpjDigitos.Length == 14)
                {
                    query = query.Where(f => f.Cnpj == cnpjDigitos);
                }
                else if (cnpjDigitos.Length > 0)
                {
                    query = query.Where(f => EF.Functions.Like(f.Cnpj, $"%{cnpjDigitos}%"));
                }
            }

            if (!string.IsNullOrWhiteSpace(fFiltro.Cidade))
            {
                string cidade = fFiltro.Cidade.Trim();
                query = query.Where(f => EF.Functions.Like(f.Endereco.Cidade, $"%{cidade}%"));
            }

            if (fFiltro.EstadoId.HasValue)
            {
                int estadoId = fFiltro.EstadoId.Value;
                query = query.Where(f => f.Endereco.EstadoId == estadoId);
            }

            if (fFiltro.Status.HasValue)
            {
                var status = fFiltro.Status.Value;
                query = query.Where(f => f.StatusAtual == status);
            }
        }

        return await query
            .OrderBy(f => f.Id)
            .ToListAsync();
    }
}