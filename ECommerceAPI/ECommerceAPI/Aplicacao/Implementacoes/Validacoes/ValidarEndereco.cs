using ECommerceAPI.Aplicacao.Interfaces;
using ECommerceAPI.Dominio.Entities.Enderecos;

namespace ECommerceAPI.Aplicacao.Implementacoes.Validacoes;

public sealed class ValidarEndereco(
    IDAO<TipoLogradouro> tipoLogradouroDao,
    IDAO<Estado> estadoDao,
    IDAO<Pais> paisDao)
{
    public async Task<List<string>> ValidarCamposComunsAsync(Endereco? endereco)
    {
        var erros = new List<string>();

        if (endereco is null)
        {
            erros.Add("Endereço é obrigatório.");
            return erros;
        }

        if (endereco.TipoLogradouroId <= 0)
        {
            erros.Add("Tipo de logradouro é obrigatório.");
        }
        else if (await tipoLogradouroDao.ObterPorIdAsync(endereco.TipoLogradouroId) is null)
        {
            erros.Add("Tipo de logradouro não encontrado no sistema.");
        }

        if (string.IsNullOrWhiteSpace(endereco.Logradouro))
        {
            erros.Add("Logradouro é obrigatório.");
        }
        else if (endereco.Logradouro.Length > 100)
        {
            erros.Add("Logradouro deve ter no máximo 100 caracteres.");
        }

        if (string.IsNullOrWhiteSpace(endereco.Numero))
        {
            erros.Add("Número do endereço é obrigatório.");
        }
        else if (endereco.Numero.Length > 10)
        {
            erros.Add("Número do endereço deve ter no máximo 10 caracteres.");
        }

        if (string.IsNullOrWhiteSpace(endereco.Bairro))
        {
            erros.Add("Bairro é obrigatório.");
        }
        else if (endereco.Bairro.Length > 60)
        {
            erros.Add("Bairro deve ter no máximo 60 caracteres.");
        }

        if (string.IsNullOrWhiteSpace(endereco.Cep))
        {
            erros.Add("CEP é obrigatório.");
        }
        else if (endereco.Cep.Length != 8 || !endereco.Cep.All(char.IsDigit))
        {
            erros.Add("CEP inválido (deve conter 8 dígitos numéricos).");
        }

        if (string.IsNullOrWhiteSpace(endereco.Cidade))
        {
            erros.Add("Cidade é obrigatória.");
        }
        else if (endereco.Cidade.Length > 60)
        {
            erros.Add("Cidade deve ter no máximo 60 caracteres.");
        }

        Estado? estado = null;
        if (endereco.EstadoId <= 0)
        {
            erros.Add("Estado é obrigatório.");
        }
        else
        {
            estado = await estadoDao.ObterPorIdAsync(endereco.EstadoId);
            if (estado is null)
            {
                erros.Add("Estado não encontrado no sistema.");
            }
        }

        if (endereco.PaisId <= 0)
        {
            erros.Add("País é obrigatório.");
        }
        else if (await paisDao.ObterPorIdAsync(endereco.PaisId) is null)
        {
            erros.Add("País não encontrado no sistema.");
        }
        else if (estado is not null && estado.PaisId != endereco.PaisId)
        {
            erros.Add("O estado selecionado não pertence ao país informado.");
        }

        return erros;
    }
}