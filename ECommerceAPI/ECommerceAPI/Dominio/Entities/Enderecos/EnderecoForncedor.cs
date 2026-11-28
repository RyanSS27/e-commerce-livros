namespace ECommerceAPI.Dominio.Entities.Enderecos;
using ECommerceAPI.Dominio.Comum;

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
        Logradouro = logradouro?.Trim() ?? string.Empty;
        Numero = numero?.Trim() ?? string.Empty;
        Complemento = string.IsNullOrWhiteSpace(complemento) ? null : complemento.Trim();
        Bairro = bairro?.Trim() ?? string.Empty;
        Cep = Normalizador.RemoverMascara(cep);
        Cidade = cidade?.Trim() ?? string.Empty;
        EstadoId = estadoId;
        PaisId = paisId;
    }
}