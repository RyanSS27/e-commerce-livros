using ECommerceAPI.Aplicacao.Interfaces;
using ECommerceAPI.Dominio.Comum;
using ECommerceAPI.Dominio.Entities;
using ECommerceAPI.Dominio.Entities.Contatos;

namespace ECommerceAPI.Aplicacao.Implementacoes.Validacoes;

public sealed class ValidarTelefones(IDAO<TipoTelefone> tipoTelefoneDao) : IStrategy
{
    public async Task<string?> ProcessarAsync(EntidadeDominio entidade)
    {
        if (entidade is not Fornecedor f)
            return "Entidade inválida: esperado um Fornecedor.";

        if (f.Telefones is null || f.Telefones.Count == 0)
            return "É obrigatório informar ao menos um telefone.";

        var erros = new List<string>();

        foreach (var tel in f.Telefones)
        {
            if (tel.TipoTelefoneId <= 0)
                erros.Add("Tipo de telefone é obrigatório.");
            else if (await tipoTelefoneDao.ObterPorIdAsync(tel.TipoTelefoneId) is null)
                erros.Add("Tipo de telefone não encontrado no sistema.");

            if (string.IsNullOrWhiteSpace(tel.Ddd) || tel.Ddd.Length != 2 || !tel.Ddd.All(char.IsDigit))
                erros.Add("DDD inválido (deve conter 2 dígitos numéricos).");

            if (string.IsNullOrWhiteSpace(tel.Numero) || tel.Numero.Length is < 8 or > 9 || !tel.Numero.All(char.IsDigit))
                erros.Add("Número de telefone inválido (deve conter 8 ou 9 dígitos numéricos).");
        }

        return erros.Count > 0 ? string.Join(" ", erros.Distinct()) : null;
    }
}