using ECommerceAPI.Aplicacao.Interfaces;
using ECommerceAPI.Dominio.Comum;

namespace ECommerceAPI.Aplicacao.Implementacoes.Validacoes;

public sealed class ComplementarDataCadastro : IStrategy
{
    public Task<string?> ProcessarAsync(EntidadeDominio entidade)
    {
        if (entidade is not EntidadeAuditavel auditavel)
            return Task.FromResult<string?>("Entidade inválida: esperado uma EntidadeAuditavel.");

        auditavel.DtCadastro = DateTime.UtcNow;
        return Task.FromResult<string?>(null);
    }
}