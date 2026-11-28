using ECommerceAPI.Dominio.Entities;
using ECommerceAPI.Dominio.Entities.Contatos;
using ECommerceAPI.Dominio.Entities.Enderecos;
using ECommerceAPI.WebApi.Dtos.FornecedorDtos;

namespace ECommerceAPI.WebApi.Dtos.Request;

public sealed class FornecedorRequest
{
    public string RazaoSocial { get; set; } = string.Empty;
    public string NomeFantasia { get; set; } = string.Empty;
    public string Cnpj { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public EnderecoDto? Endereco { get; set; }
    public List<TelefoneDto> Telefones { get; set; } = [];

    public Fornecedor ParaEntidade()
    {
        EnderecoFornecedor endereco = null!;
        if (Endereco is not null)
        {
            endereco = new EnderecoFornecedor(
                Endereco.TipoLogradouroId,
                Endereco.Logradouro,
                Endereco.Numero,
                Endereco.Complemento,
                Endereco.Bairro,
                Endereco.Cep,
                Endereco.Cidade,
                Endereco.EstadoId,
                Endereco.PaisId);
        }

        var telefones = new List<Telefone>();
        if (Telefones is not null)
        {
            foreach (var tel in Telefones)
            {
                telefones.Add(new Telefone(tel.TipoTelefoneId, tel.Ddd, tel.Numero));
            }
        }

        return new Fornecedor(RazaoSocial, NomeFantasia, Cnpj, Email, endereco, telefones);
    }
}