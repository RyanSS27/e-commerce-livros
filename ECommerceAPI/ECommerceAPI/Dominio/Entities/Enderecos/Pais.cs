using ECommerceAPI.Dominio.Comum;

namespace ECommerceAPI.Dominio.Entities.Enderecos;

public sealed class Pais : EntidadeDominio
{
    public string Nome { get; private set; } = string.Empty;

    private Pais() { }

    public Pais(int id, string nome)
    {
        Id = id;
        Nome = nome;  
    } 
}