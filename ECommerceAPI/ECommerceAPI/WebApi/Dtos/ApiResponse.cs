namespace ECommerceAPI.WebApi.Dtos;

public sealed class ApiResponse<T>
{
    public bool Sucesso { get; set; }
    public IReadOnlyList<string> Mensagens { get; set; } = [];
    public T? Dados { get; set; }
}