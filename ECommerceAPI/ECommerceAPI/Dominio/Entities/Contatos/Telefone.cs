namespace ECommerceAPI.Dominio.Entities.Contatos;

public class Telefone
{
    public int TipoTelefoneId { get; private set; }
    public TipoTelefone? TipoTelefone { get; private set; }
    public string Ddd { get; private set; } = string.Empty;
    public string Numero { get; private set; } = string.Empty;

    protected Telefone() { }

    public Telefone(int tipoTelefoneId, string ddd, string numero)
    {
        TipoTelefoneId = tipoTelefoneId;
        Ddd = SomenteDigitos(ddd);
        Numero = SomenteDigitos(numero);
    }

    private static string SomenteDigitos(string? valor)
    {
        if (string.IsNullOrWhiteSpace(valor))
        {
            return string.Empty;
        }

        return new string(valor.Where(char.IsDigit).ToArray());
    }
}