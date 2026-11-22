namespace ECommerceAPI.Dominio.Entities.Enderecos;

public sealed class EnderecoFornecedor : Endereco
{
    public string? Complemento { get; private set; }

    private EnderecoFornecedor() { }

    public EnderecoFornecedor(
        int tipoLogradouroId,
        string logradouro,
        string numero,
        string? complemento,
        string bairro,
        string cep,
        string cidade,
        int estadoId,
        int paisId)
    {
        Atualizar(tipoLogradouroId, logradouro, numero, complemento, bairro, cep, cidade, estadoId, paisId);
    }

    public void Atualizar(
        int tipoLogradouroId,
        string logradouro,
        string numero,
        string? complemento,
        string bairro,
        string cep,
        string cidade,
        int estadoId,
        int paisId)
    {
        TipoLogradouroId = tipoLogradouroId;
        Logradouro = logradouro.Trim();
        Numero = numero.Trim();
        Complemento = string.IsNullOrWhiteSpace(complemento) ? null : complemento.Trim();
        Bairro = bairro.Trim();
        Cep = cep.Trim();
        Cidade = cidade.Trim();
        EstadoId = estadoId;
        PaisId = paisId;
    }
}