using ECommerceAPI.Dominio.Entities;
using ECommerceAPI.Dominio.Filtros;

namespace ECommerceAPI.Dominio.Interfaces;

public interface IFornecedorDao
{
    Task AdicionarAsync(Fornecedor fornecedor);
    Task AtualizarAsync(Fornecedor fornecedor);
    Task<Fornecedor?> BuscarPorIdAsync(int id);
    Task<IEnumerable<Fornecedor>> BuscarPorFiltrosAsync(FornecedorFiltroPesquisa filtro);
}