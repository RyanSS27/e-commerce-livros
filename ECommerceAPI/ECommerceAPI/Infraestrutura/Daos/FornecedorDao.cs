using ECommerceAPI.Dominio.Entities;
using ECommerceAPI.Dominio.Filtros;
using ECommerceAPI.Dominio.Interfaces;
using ECommerceAPI.Infraestrutura.Banco;
using Microsoft.EntityFrameworkCore;

namespace ECommerceAPI.Infraestrutura.Daos;

public class FornecedorDao : IFornecedorDao
{
    private readonly AppDbContext _contexto;

    public FornecedorDao(AppDbContext contexto)
    {
        _contexto = contexto;
    }

    public async Task AdicionarAsync(Fornecedor fornecedor)
    {
        await _contexto.Fornecedores.AddAsync(fornecedor);
        await _contexto.SaveChangesAsync();
    }

    public async Task AtualizarAsync(Fornecedor fornecedor)
    {
        _contexto.Fornecedores.Update(fornecedor);
        await _contexto.SaveChangesAsync();
    }

    public async Task<Fornecedor?> BuscarPorIdAsync(int id)
    {
        // aqui mantemos o rastreamento (tracking) ativo 
        return await _contexto.Fornecedores
            .Include(f => f.Endereco)
            .Include(f => f.HistoricosStatus) // Carrega o histórico junto, por enquanto
            .FirstOrDefaultAsync(f => f.Id == id);
    }

    public async Task<IEnumerable<Fornecedor>> BuscarPorFiltrosAsync(FornecedorFiltroPesquisa filtro)
    {
        // O Tracking guarda uma cópia da entidade original para que, quando formos salvar as alterações na aplicação,
        // ela compara a original com a nova versão para montar uma query otimizada de alteração. Muito dahora! 
        // NoTracking significa que o obj é somente leitura, logo não precisamos da cópia.
        var query = _contexto.Fornecedores.AsNoTracking().AsQueryable(); 
        
        if (!string.IsNullOrWhiteSpace(filtro.NomeFantasia))
        {
            // Contains significa "contem isso aqui: nanana", é convertido em um Like básico SQL  
            query = query.Where(f => f.NomeFantasia.Contains(filtro.NomeFantasia) || 
                                     f.RazaoSocial.Contains(filtro.NomeFantasia));
        }

        if (!string.IsNullOrWhiteSpace(filtro.Cnpj))
        {
            query = query.Where(f => f.Cnpj == filtro.Cnpj);
        }

        if (filtro.IsAtivo.HasValue)
        {
            query = query.Where(f => f.IsAtivo == filtro.IsAtivo.Value);
        }

        return await query.ToListAsync();
    }
}