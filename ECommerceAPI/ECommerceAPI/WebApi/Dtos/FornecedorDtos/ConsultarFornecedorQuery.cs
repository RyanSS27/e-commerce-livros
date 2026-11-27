using ECommerceAPI.Aplicacao.Dtos;
using ECommerceAPI.Dominio.Enums;

namespace ECommerceAPI.WebApi.Dtos.Request;

public sealed class ConsultarFornecedorQuery
{
    public int? Codigo { get; set; }
    public string? RazaoSocial { get; set; }
    public string? NomeFantasia { get; set; }
    public string? Cnpj { get; set; }
    public string? Cidade { get; set; }
    public int? EstadoId { get; set; }
    public StatusFornecedor? Status { get; set; }

    public FiltroFornecedor ParaFiltro()
    {
        return new FiltroFornecedor
        {
            Codigo = Codigo,
            RazaoSocial = RazaoSocial,
            NomeFantasia = NomeFantasia,
            Cnpj = Cnpj,
            Cidade = Cidade,
            EstadoId = EstadoId,
            Status = Status
        };
    }
}