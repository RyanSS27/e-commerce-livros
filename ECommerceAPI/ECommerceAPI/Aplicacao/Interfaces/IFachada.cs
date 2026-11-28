using ECommerceAPI.Aplicacao.Dtos;
using ECommerceAPI.Dominio.Comum;
using ECommerceAPI.Dominio.Entities;

namespace ECommerceAPI.Aplicacao.Interfaces;

public interface IFachada<T> where T : EntidadeDominio
{
    Task<Resultado<T>> SalvarAsync(T entidade, int? usuarioId);
    Task<Resultado<T>> AlterarAsync(int id, T entidade, int? usuarioId);
    Task<Resultado<T>> InativarAsync(int id, int categoriaId, string justificativa, int? usuarioId);
    Task<Resultado<T>> AtivarAsync(int id, int categoriaId, string justificativa, int? usuarioId);
    Task<Resultado<T>> ConsultarAsync(Filtro filtro, int? usuarioId);
    Task<Resultado<T>> VisualizarAsync(int id, int? usuarioId);
}