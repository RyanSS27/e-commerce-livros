using ECommerceAPI.Dominio.Enums;

namespace ECommerceAPI.Aplicacao.Dtos;

public sealed class FiltroFornecedor : Filtro
{
    public int? Codigo { get; set; }
    public string? RazaoSocial { get; set; }
    public string? NomeFantasia { get; set; }
    public string? Cnpj { get; set; }
    public string? Cidade { get; set; }
    public int? EstadoId { get; set; }
    public StatusFornecedor? Status { get; set; }
}