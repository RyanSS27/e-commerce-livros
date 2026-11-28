namespace ECommerceAPI.WebApi.Dtos.FornecedorDtos;

public sealed class HistoricoStatusDto
{
    public int Id { get; set; }
    public string TipoEvento { get; set; } = string.Empty;
    public int CategoriaId { get; set; }
    public string? CategoriaNome { get; set; }
    public string Justificativa { get; set; } = string.Empty;
    public int UsuarioId { get; set; }
    public string? UsuarioNome { get; set; }
    public DateTime DataHora { get; set; }
}