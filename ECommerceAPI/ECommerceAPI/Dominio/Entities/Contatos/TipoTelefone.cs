using ECommerceAPI.Dominio.Comum;

namespace ECommerceAPI.Dominio.Entities.Contatos;

public class TipoTelefone : EntidadeDominio
{
    public string Nome { get; private set; } = string.Empty;

    public TipoTelefone(int id, string nome)
    {
        Id = id;
        Nome = nome;
    }
}