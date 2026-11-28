namespace ECommerceAPI.WebApi.Dtos.Request;

public sealed class MovimentarStatusRequest
{
    public int CategoriaId { get; set; }
    public string Justificativa { get; set; } = string.Empty;
}