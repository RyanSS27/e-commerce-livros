using ECommerceAPI.Aplicacao.Dtos;
using ECommerceAPI.Dominio.Comum;
using ECommerceAPI.Dominio.Entities;

namespace ECommerceAPI.Aplicacao.Interfaces;

public interface IFachada<T> where T : EntidadeDominio
{
    Task<Resultado<T>> SalvarAsync(T entidade, Usuario usuario);
    Task<Resultado<T>> AlterarAsync(int id, T dadosAtualizados, Usuario usuario);
    Task<Resultado<T>> InativarAsync(int id, int categoriaId, string justificativa, Usuario usuario);
    Task<Resultado<T>> AtivarAsync(int id, int categoriaId, string justificativa, Usuario usuario);
    Task<Resultado<T>> ConsultarAsync(Filtro filtro, Usuario usuario);
    Task<Resultado<T>> VisualizarAsync(int id, Usuario usuario);
}