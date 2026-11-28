using ECommerceAPI.Aplicacao.Interfaces;
using ECommerceAPI.Dominio.Comum;
using ECommerceAPI.Dominio.Entities;

namespace ECommerceAPI.Aplicacao.Implementacoes.Validacoes;

public sealed class ValidarDadosObrigatoriosFornecedor : IStrategy
{
    public Task<string?> ProcessarAsync(EntidadeDominio entidade)
    {
        if (entidade is not Fornecedor f)
            return Task.FromResult<string?>("Entidade inválida: esperado um Fornecedor.");

        var erros = new List<string>();

        if (string.IsNullOrWhiteSpace(f.RazaoSocial))
            erros.Add("Razão Social é obrigatória.");
        else if (f.RazaoSocial.Length > 100)
            erros.Add("Razão Social deve ter no máximo 100 caracteres.");

        if (string.IsNullOrWhiteSpace(f.NomeFantasia))
            erros.Add("Nome Fantasia é obrigatório.");
        else if (f.NomeFantasia.Length > 60)
            erros.Add("Nome Fantasia deve ter no máximo 60 caracteres.");

        if (string.IsNullOrWhiteSpace(f.Email))
            erros.Add("E-mail é obrigatório.");
        else if (f.Email.Length > 100)
            erros.Add("E-mail deve ter no máximo 100 caracteres.");

        return Task.FromResult(erros.Count > 0 ? string.Join(" ", erros) : null);
    }
}