using ECommerceAPI.Dominio.Comum;
using ECommerceAPI.Dominio.Enums;

namespace ECommerceAPI.Dominio.Entities;

public sealed class Categoria : EntidadeDominio
{
    public string Nome { get; private set; } = string.Empty;
    public TipoMovimentacaoStatus Tipo { get; private set; } // Separa categorias de Ativação vs. Inativação (UC 11.4)

    private Categoria() { } // Construtor privado para materialização do EF Core
    public Categoria(int id, string nome, TipoMovimentacaoStatus tipo)
    {
        Id = id;
        Nome = nome;
        Tipo = tipo;
    }
}