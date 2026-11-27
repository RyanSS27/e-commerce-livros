namespace ECommerceAPI.WebApi.Dtos.FornecedorDtos;

public sealed class TelefoneDto
{
    public int TipoTelefoneId { get; set; }
    public string? TipoTelefoneNome { get; set; }
    public string Ddd { get; set; } = string.Empty;
    public string Numero { get; set; } = string.Empty;
}