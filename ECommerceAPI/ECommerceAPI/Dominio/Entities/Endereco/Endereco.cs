using System.Text.RegularExpressions;
using ECommerceAPI.Dominio.ExcecoesDominio;

namespace ECommerceAPI.Dominio.Entities.Endereco;

public abstract class Endereco
{
    public int Id { get; protected set; }
    public TipoLogradouro TipoLogradouro { get; private set; } = null!;
    public string Logradouro { get; private set; } = string.Empty;
    public string Numero { get; private set; } = string.Empty;
    public string Bairro { get; private set; } = string.Empty;
    public string Cep { get; private set; } = string.Empty;
    public string Cidade { get; private set; } = string.Empty;
    public Estado Estado { get; private set; } = null!;
    public Pais Pais { get; private set; } = null!;

    protected Endereco() { }

    public void AlterarTipoLogradouro(TipoLogradouro tipoLogradouro)
    {
        ValidarTipoLogradouro(tipoLogradouro);
        TipoLogradouro = tipoLogradouro;
    }

    public void AlterarLogradouro(string logradouro)
    {
        ValidarLogradouro(logradouro);
        Logradouro = logradouro.Trim();
    }

    public void AlterarNumero(string numero)
    {
        ValidarNumero(numero);
        Numero = numero.Trim();
    }

    public void AlterarBairro(string bairro)
    {
        ValidarBairro(bairro);
        Bairro = bairro.Trim();
    }

    public void AlterarCep(string cep)
    {
        ValidarCep(cep);
        Cep = ExtrairApenasNumeros(cep);
    }

    public void AlterarCidade(string cidade)
    {
        ValidarCidade(cidade);
        Cidade = cidade.Trim();
    }

    public void AlterarEstado(Estado estado)
    {
        ValidarEstado(estado);
        Estado = estado;
    }

    public void AlterarPais(Pais pais)
    {
        ValidarPais(pais);
        Pais = pais;
    }

    public void AtualizarDadosBase(
        TipoLogradouro tipoLogradouro,
        string logradouro,
        string numero,
        string bairro,
        string cep,
        string cidade,
        Estado estado,
        Pais pais)
    {
        AlterarTipoLogradouro(tipoLogradouro);
        AlterarLogradouro(logradouro);
        AlterarNumero(numero);
        AlterarBairro(bairro);
        AlterarCep(cep);
        AlterarCidade(cidade);
        AlterarEstado(estado);
        AlterarPais(pais);
    }

    public static void ValidarTipoLogradouro(TipoLogradouro tipoLogradouro)
    {
        if (tipoLogradouro == null)
            throw new ExcecaoDominio("O Tipo de Logradouro é obrigatório. Selecione uma opção válida da lista (ex: Rua, Avenida, Alameda, Praça).");
    }

    public static void ValidarLogradouro(string logradouro)
    {
        if (string.IsNullOrWhiteSpace(logradouro))
            throw new ExcecaoDominio("O Logradouro é obrigatório. Informe o nome da via sem o tipo (ex: Paulista, das Flores, XV de Novembro).");

        string textoLimpo = logradouro.Trim();
        if (textoLimpo.Length > 100)
            throw new ExcecaoDominio($"O Logradouro deve ter no máximo 100 caracteres. Você digitou {textoLimpo.Length} caracteres.");
    }

    public static void ValidarNumero(string numero)
    {
        if (string.IsNullOrWhiteSpace(numero))
            throw new ExcecaoDominio("O Número do endereço é obrigatório. Caso o local não possua número oficial, informe 'S/N'.");

        string textoLimpo = numero.Trim();
        if (textoLimpo.Length > 10)
            throw new ExcecaoDominio($"O Número do endereço deve ter no máximo 10 caracteres (ex: 123, 1024-A, S/N). Você digitou {textoLimpo.Length} caracteres.");
    }

    public static void ValidarBairro(string bairro)
    {
        if (string.IsNullOrWhiteSpace(bairro))
            throw new ExcecaoDominio("O Bairro é obrigatório. Informe o nome do bairro (ex: Centro, Bela Vista, Vila Mariana).");

        string textoLimpo = bairro.Trim();
        if (textoLimpo.Length > 60)
            throw new ExcecaoDominio($"O Bairro deve ter no máximo 60 caracteres. Você digitou {textoLimpo.Length} caracteres.");
    }

    public static void ValidarCep(string cep)
    {
        if (string.IsNullOrWhiteSpace(cep))
            throw new ExcecaoDominio("O CEP é obrigatório. Digite os 8 números do CEP (ex: 01310100 ou 01310-100).");

        string apenasNumeros = ExtrairApenasNumeros(cep);

        if (apenasNumeros.Length != 8)
            throw new ExcecaoDominio($"O CEP '{cep}' é inválido. O CEP deve conter exatamente 8 dígitos numéricos (ex: 01310100 ou 01310-100).");
    }

    public static void ValidarCidade(string cidade)
    {
        if (string.IsNullOrWhiteSpace(cidade))
            throw new ExcecaoDominio("A Cidade é obrigatória. Informe o nome da cidade (ex: São Paulo, Campinas, Santos).");

        string textoLimpo = cidade.Trim();
        if (textoLimpo.Length > 60)
            throw new ExcecaoDominio($"A Cidade deve ter no máximo 60 caracteres. Você digitou {textoLimpo.Length} caracteres.");
    }

    public static void ValidarEstado(Estado estado)
    {
        if (estado == null)
            throw new ExcecaoDominio("O Estado (UF) é obrigatório. Selecione um estado válido da lista (ex: SP, RJ, MG).");
    }

    public static void ValidarPais(Pais pais)
    {
        if (pais == null)
            throw new ExcecaoDominio("O País é obrigatório. Selecione um país válido da lista (ex: Brasil).");
    }

    protected static string ExtrairApenasNumeros(string texto)
    {
        if (string.IsNullOrEmpty(texto))
            return string.Empty;

        return Regex.Replace(texto, @"[^\d]", "");
    }
}