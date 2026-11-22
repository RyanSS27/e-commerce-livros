namespace ECommerceAPI.Dominio.Entities.Telefones;

public sealed class Telefone
{
    public int TipoTelefoneId { get; private set; }
    public TipoTelefone? TipoTelefone { get; private set; }
    public string Ddd { get; private set; } = string.Empty;
    public string Numero { get; private set; } = string.Empty;

    private Telefone() { }

    public Telefone(int tipoTelefoneId, string ddd, string numero)
    {
        TipoTelefoneId = tipoTelefoneId;
        Ddd = ddd.Trim();
        Numero = numero.Trim();
    }
}