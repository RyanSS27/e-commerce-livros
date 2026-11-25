using ECommerceAPI.Aplicacao.Interfaces;
using ECommerceAPI.Dominio.Comum;
using ECommerceAPI.Dominio.Entities;

namespace ECommerceAPI.Aplicacao.Implementacoes.Validacoes;

public sealed class ValidarCnpj : IStrategy
{
    public Task<string?> ProcessarAsync(EntidadeDominio entidade)
    {
        if (entidade is not Fornecedor f)
            return Task.FromResult<string?>("Entidade inválida: esperado um Fornecedor.");

        if (string.IsNullOrWhiteSpace(f.Cnpj))
            return Task.FromResult<string?>("CNPJ é obrigatório.");

        if (f.Cnpj.Length != 14 || !f.Cnpj.All(char.IsDigit))
            return Task.FromResult<string?>("CNPJ inválido (deve conter exatamente 14 dígitos numéricos).");

        return Task.FromResult<string?>(null);
    }
}