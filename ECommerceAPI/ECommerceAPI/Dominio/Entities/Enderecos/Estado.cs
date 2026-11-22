using ECommerceAPI.Dominio.Comum;

namespace ECommerceAPI.Dominio.Entities.Enderecos;

public sealed class Estado : EntidadeDominio
{
    public string Nome { get; private set; } = string.Empty;
    public string Uf { get; private set; } = string.Empty;

    private Estado() { }
    public Estado(int id, string nome, string uf)
    {
        Id = id;
        Nome = nome;
        Uf = uf;
    }
}