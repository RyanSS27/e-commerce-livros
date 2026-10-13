using ECommerceAPI.Dominio.ExcecoesDominio;

namespace ECommerceAPI.Dominio.Entities.Endereco;

public class EnderecoFornecedor : Endereco
{
    public string? Complemento { get; private set; }

    protected EnderecoFornecedor() { }

    public EnderecoFornecedor(
        TipoLogradouro tipoLogradouro,
        string logradouro,
        string numero,
        string? complemento,
        string bairro,
        string cep,
        string cidade,
        Estado estado,
        Pais pais)
    {
        AtualizarDadosFornecedor(tipoLogradouro, logradouro, numero, complemento, bairro, cep, cidade, estado, pais);
    }

    public void AlterarComplemento(string? complemento)
    {
        ValidarComplemento(complemento);
        Complemento = string.IsNullOrWhiteSpace(complemento) ? null : complemento.Trim();
    }

    public void AtualizarDadosFornecedor(
        TipoLogradouro tipoLogradouro,
        string logradouro,
        string numero,
        string? complemento,
        string bairro,
        string cep,
        string cidade,
        Estado estado,
        Pais pais)
    {
        AtualizarDadosBase(tipoLogradouro, logradouro, numero, bairro, cep, cidade, estado, pais);
        AlterarComplemento(complemento);
    }

    public static void ValidarComplemento(string? complemento)
    {
        if (!string.IsNullOrWhiteSpace(complemento))
        {
            string textoLimpo = complemento.Trim();
            if (textoLimpo.Length > 60)
            {
                throw new ExcecaoDominio($"O Complemento é opcional, mas deve ter no máximo 60 caracteres (ex: Bloco A, Sala 42, Galpão 3). Você digitou {textoLimpo.Length} caracteres.");
            }
        }
    }
}