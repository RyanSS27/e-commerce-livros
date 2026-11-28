namespace ECommerceAPI.WebApi.Dtos.FornecedorDtos;

public sealed class EnderecoDto
{
    public int TipoLogradouroId { get; set; }
    public string? TipoLogradouroNome { get; set; }
    public string Logradouro { get; set; } = string.Empty;
    public string Numero { get; set; } = string.Empty;
    public string? Complemento { get; set; }
    public string Bairro { get; set; } = string.Empty;
    public string Cep { get; set; } = string.Empty;
    public string Cidade { get; set; } = string.Empty;
    public int EstadoId { get; set; }
    public string? EstadoNome { get; set; }
    public string? EstadoUf { get; set; }
    public int PaisId { get; set; }
    public string? PaisNome { get; set; }
}