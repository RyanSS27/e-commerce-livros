using ECommerceAPI.Aplicacao.Interfaces;
using ECommerceAPI.Dominio.Comum;
using ECommerceAPI.Dominio.Entities;

namespace ECommerceAPI.Aplicacao.Implementacoes.Validacoes;

public sealed class DefinirStatusAtivo : IStrategy
{
    public Task<string?> ProcessarAsync(EntidadeDominio entidade)
    {
        if (entidade is not Fornecedor f)
            return Task.FromResult<string?>("Entidade inválida: esperado um Fornecedor.");

        f.DefinirStatusInicialAtivo();
        return Task.FromResult<string?>(null);
    }
}