using ECommerceAPI.Dominio.ExcecoesDominio;

namespace ECommerceAPI.Dominio.Entities.Telefone;

using System.Text.RegularExpressions;

public class Telefone
{
    public TipoTelefone Tipo { get; private set; } = null!;
    public string Ddd { get; private set; } = string.Empty;
    public string Numero { get; private set; } = string.Empty;

    protected Telefone() { }

    public Telefone(TipoTelefone tipo, string ddd, string numero)
    {
        AtualizarDados(tipo, ddd, numero);
    }

    public void AlterarTipo(TipoTelefone tipo)
    {
        ValidarTipo(tipo);
        Tipo = tipo;
    }

    public void AlterarDdd(string ddd)
    {
        ValidarDdd(ddd);
        Ddd = ExtrairApenasNumeros(ddd);
    }

    public void AlterarNumero(string numero)
    {
        ValidarNumero(numero);
        Numero = ExtrairApenasNumeros(numero);
    }

    public void AtualizarDados(TipoTelefone tipo, string ddd, string numero)
    {
        AlterarTipo(tipo);
        AlterarDdd(ddd);
        AlterarNumero(numero);
    }

    public static void ValidarTipo(TipoTelefone tipo)
    {
        if (tipo == null)
            throw new ExcecaoDominio("O Tipo de Telefone é obrigatório. Selecione uma opção válida (ex: Comercial, Celular, Residencial).");
    }

    public static void ValidarDdd(string ddd)
    {
        if (string.IsNullOrWhiteSpace(ddd))
            throw new ExcecaoDominio("O DDD é obrigatório. Digite os 2 números do DDD referente à sua região (ex: 11, 19, 21).");

        string apenasNumeros = ExtrairApenasNumeros(ddd);

        if (apenasNumeros.Length != 2)
            throw new ExcecaoDominio($"O DDD '{ddd}' é inválido. O DDD deve conter exatamente 2 dígitos numéricos (ex: 11 para São Paulo).");
    }

    public static void ValidarNumero(string numero)
    {
        if (string.IsNullOrWhiteSpace(numero))
            throw new ExcecaoDominio("O Número do telefone é obrigatório. Digite apenas os números do telefone (ex: 988887777 para celular ou 33334444 para fixo).");

        string apenasNumeros = ExtrairApenasNumeros(numero);

        if (apenasNumeros.Length < 8 || apenasNumeros.Length > 9)
            throw new ExcecaoDominio($"O número de telefone '{numero}' é inválido. O telefone deve ter 8 dígitos (fixo) ou 9 dígitos (celular/comercial). Você informou {apenasNumeros.Length} dígitos.");
    }

    private static string ExtrairApenasNumeros(string texto)
    {
        if (string.IsNullOrEmpty(texto))
            return string.Empty;

        return Regex.Replace(texto, @"[^\d]", "");
    }
}