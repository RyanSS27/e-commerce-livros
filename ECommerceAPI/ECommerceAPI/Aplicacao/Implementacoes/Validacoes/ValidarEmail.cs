using System.Net.Mail;
using ECommerceAPI.Aplicacao.Interfaces;
using ECommerceAPI.Dominio.Comum;
using ECommerceAPI.Dominio.Entities;

namespace ECommerceAPI.Aplicacao.Implementacoes.Validacoes;

public sealed class ValidarEmail : IStrategy
{
    public Task<string?> ProcessarAsync(EntidadeDominio entidade)
    {
        if (entidade is not Fornecedor f)
            return Task.FromResult<string?>("Entidade inválida: esperado um Fornecedor.");

        if (string.IsNullOrWhiteSpace(f.Email))
            return Task.FromResult<string?>(null);

        var valido = MailAddress.TryCreate(f.Email, out var mail)
                     && mail.Address == f.Email
                     && f.Email.Contains('.');

        return Task.FromResult(valido ? null : "E-mail inválido.");
    }
}