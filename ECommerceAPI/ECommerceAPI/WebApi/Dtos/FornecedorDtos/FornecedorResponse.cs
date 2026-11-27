using ECommerceAPI.Dominio.Entities;
using ECommerceAPI.WebApi.Dtos.FornecedorDtos;

namespace ECommerceAPI.WebApi.Dtos.Response;

public sealed class FornecedorResponse
{
    public int Codigo { get; set; }
    public DateTime DtCadastro { get; set; }
    public string RazaoSocial { get; set; } = string.Empty;
    public string NomeFantasia { get; set; } = string.Empty;
    public string Cnpj { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public EnderecoDto? Endereco { get; set; }
    public List<TelefoneDto> Telefones { get; set; } = [];
    public List<HistoricoStatusDto> HistoricosStatus { get; set; } = [];

    public static FornecedorResponse DeEntidade(Fornecedor f)
    {
        EnderecoDto? endereco = null;
        if (f.Endereco is not null)
        {
            endereco = new EnderecoDto
            {
                TipoLogradouroId = f.Endereco.TipoLogradouroId,
                TipoLogradouroNome = f.Endereco.TipoLogradouro?.Nome,
                Logradouro = f.Endereco.Logradouro,
                Numero = f.Endereco.Numero,
                Complemento = f.Endereco.Complemento,
                Bairro = f.Endereco.Bairro,
                Cep = f.Endereco.Cep,
                Cidade = f.Endereco.Cidade,
                EstadoId = f.Endereco.EstadoId,
                EstadoNome = f.Endereco.Estado?.Nome,
                EstadoUf = f.Endereco.Estado?.Uf,
                PaisId = f.Endereco.PaisId,
                PaisNome = f.Endereco.Pais?.Nome
            };
        }

        var telefones = new List<TelefoneDto>();
        foreach (var tel in f.Telefones)
        {
            telefones.Add(new TelefoneDto
            {
                TipoTelefoneId = tel.TipoTelefoneId,
                TipoTelefoneNome = tel.TipoTelefone?.Nome,
                Ddd = tel.Ddd,
                Numero = tel.Numero
            });
        }

        var historicos = new List<HistoricoStatusDto>();
        foreach (var hist in f.HistoricosStatus)
        {
            historicos.Add(new HistoricoStatusDto
            {
                Id = hist.Id,
                TipoEvento = hist.TipoEvento.ToString(),
                CategoriaId = hist.CategoriaId,
                CategoriaNome = hist.Categoria?.Nome,
                Justificativa = hist.Justificativa,
                UsuarioId = hist.UsuarioId,
                UsuarioNome = hist.Usuario?.Nome,
                DataHora = hist.DtCadastro
            });
        }

        return new FornecedorResponse
        {
            Codigo = f.Id,
            DtCadastro = f.DtCadastro,
            RazaoSocial = f.RazaoSocial,
            NomeFantasia = f.NomeFantasia,
            Cnpj = f.Cnpj,
            Email = f.Email,
            Status = f.StatusAtual.ToString(),
            Endereco = endereco,
            Telefones = telefones,
            HistoricosStatus = historicos
        };
    }
}