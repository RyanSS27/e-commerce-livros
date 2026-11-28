using ECommerceAPI.Aplicacao.Dtos;
using ECommerceAPI.Aplicacao.Interfaces;
using ECommerceAPI.Dominio.Comum;
using ECommerceAPI.Dominio.Entities;

namespace ECommerceAPI.Aplicacao.Implementacoes.Validacoes;

public sealed class ValidarCnpjUnico(IDAO<Fornecedor> dao) : IStrategy
{
    public async Task<string?> ProcessarAsync(EntidadeDominio entidade)
    {
        if (entidade is not Fornecedor f)
            return "Entidade inválida: esperado um Fornecedor.";

        if (string.IsNullOrWhiteSpace(f.Cnpj))
            return null;

        var existentes = await dao.ConsultarAsync(new FiltroFornecedor { Cnpj = f.Cnpj });
        var conflitante = existentes.FirstOrDefault(x => x.Id != f.Id);

        return conflitante is not null
            ? $"CNPJ já cadastrado no sistema para o fornecedor código {conflitante.Id}."
            : null;
    }
}