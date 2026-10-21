namespace ECommerceAPI.Dominio.Filtros;

public class FornecedorFiltroPesquisa
{
    public string? NomeFantasia { get; set; }
    public string? Cnpj { get; set; }

    // null = Todos os status
    // true = Apenas Ativos
    // false = Apenas Inativos
    public bool? IsAtivo { get; set; } 
}