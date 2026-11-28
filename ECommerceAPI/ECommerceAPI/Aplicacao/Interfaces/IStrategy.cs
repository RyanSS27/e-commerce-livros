using ECommerceAPI.Dominio.Comum;

namespace ECommerceAPI.Aplicacao.Interfaces;

public interface IStrategy
{
    Task<string?> ProcessarAsync(EntidadeDominio entidade);
}