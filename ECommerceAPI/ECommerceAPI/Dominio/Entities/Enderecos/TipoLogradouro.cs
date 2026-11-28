using ECommerceAPI.Dominio.Comum;

namespace ECommerceAPI.Dominio.Entities.Enderecos;

public sealed class TipoLogradouro : EntidadeDominio
{
    public string Nome { get; private set; } = string.Empty;

    private TipoLogradouro() { }

    public TipoLogradouro(int id, string nome)
    {
        Id = id;
        Nome = nome;  
    } 
}