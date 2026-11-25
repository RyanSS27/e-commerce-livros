namespace ECommerceAPI.Dominio.Comum;

public abstract class Normalizador
{
    public static string RemoverMascara(string? valor)
    {
        if (string.IsNullOrWhiteSpace(valor))
            return string.Empty;

        return new string(valor
            .Where(c => c is not ('.' or '-' or '/' or '(' or ')' or ' '))
            .ToArray());
    }
}