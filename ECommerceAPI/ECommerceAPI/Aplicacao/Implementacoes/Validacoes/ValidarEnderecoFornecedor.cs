using ECommerceAPI.Aplicacao.Interfaces;
using ECommerceAPI.Dominio.Comum;
using ECommerceAPI.Dominio.Entities;

namespace ECommerceAPI.Aplicacao.Implementacoes.Validacoes;

public sealed class ValidarEnderecoFornecedor(ValidarEndereco validarEndereco) : IStrategy
{
    public async Task<string?> ProcessarAsync(EntidadeDominio entidade)
    {
        if (entidade is not Fornecedor f)
            return "Entidade inválida: esperado um Fornecedor.";

        var erros = await validarEndereco.ValidarCamposComunsAsync(f.Endereco);

        if (f.Endereco?.Complemento is not null && f.Endereco.Complemento.Length > 60)
            erros.Add("Complemento deve ter no máximo 60 caracteres.");

        return erros.Count > 0 ? string.Join(" ", erros) : null;
    }
}