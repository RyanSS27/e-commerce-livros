using ECommerceAPI.Aplicacao.Dtos;
using ECommerceAPI.Dominio.Comum;

namespace ECommerceAPI.Aplicacao.Interfaces;

public interface IDAO<T> where T : EntidadeDominio
{
    Task SalvarAsync(T entidade);
    Task AlterarAsync(T entidade);
    Task<T?> ObterPorIdAsync(int id);
    Task<List<T>> ConsultarAsync(Filtro filtro);
    Task IniciarTransacaoAsync();
    Task ConfirmarTransacaoAsync();
    Task DesfazerTransacaoAsync();
}