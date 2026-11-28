using ECommerceAPI.Dominio.Comum;

namespace ECommerceAPI.Dominio.Entities.Enderecos;

public sealed class Estado : EntidadeDominio
{
    public string Nome { get; private set; } = string.Empty;
    public string Uf { get; private set; } = string.Empty;
    public int PaisId { get; private set; }
    public Pais? Pais { get; private set; }

    private Estado() { }

    public Estado(int id, string nome, string uf, int paisId)
    {
        Id = id;
        Nome = nome;
        Uf = uf;
        PaisId = paisId;
    }
}
