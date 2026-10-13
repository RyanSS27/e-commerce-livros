using ECommerceAPI.Dominio.ExcecoesDominio;

namespace ECommerceAPI.Dominio.Entities.Telefone;

public class Categoria
{
    public int Id { get; private set; }
    public string Nome { get; private set; } = string.Empty;
    public string Contexto { get; private set; } = string.Empty;

    protected Categoria() { }

    public Categoria(int id, string nome, string contexto)
    {
        ValidarId(id);
        ValidarNome(nome);
        ValidarContexto(contexto);

        Id = id;
        Nome = nome.Trim();
        Contexto = contexto.Trim().ToUpper();
    }

    public static void ValidarId(int id)
    {
        if (id <= 0)
            throw new ExcecaoDominio("A Categoria selecionada é inválida. Selecione uma opção de categoria cadastrada no sistema.");
    }

    public static void ValidarNome(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ExcecaoDominio("O nome da Categoria é obrigatório.");
    }

    public static void ValidarContexto(string contexto)
    {
        if (string.IsNullOrWhiteSpace(contexto))
            throw new ExcecaoDominio("O contexto da Categoria é obrigatório (ex: FORNECEDOR ou LIVRO).");

        string contextoLimpo = contexto.Trim().ToUpper();
        if (contextoLimpo != "FORNECEDOR" && contextoLimpo != "LIVRO")
            throw new ExcecaoDominio($"O contexto '{contexto}' é inválido. Os contextos permitidos são apenas 'FORNECEDOR' ou 'LIVRO'.");
    }
}