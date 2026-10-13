using ECommerceAPI.Dominio.ExcecoesDominio;

namespace ECommerceAPI.Dominio.Entities.Endereco;


public class Pais
{
    public int Id { get; private set; }
    public string Nome { get; private set; } = string.Empty;

    protected Pais() { }

    public Pais(int id, string nome)
    {
        ValidarId(id);
        ValidarNome(nome);

        Id = id;
        Nome = nome.Trim();
    }

    public static void ValidarId(int id)
    {
        if (id <= 0)
            throw new ExcecaoDominio("O País selecionado é inválido. Selecione uma opção válida da lista.");
    }

    public static void ValidarNome(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ExcecaoDominio("O nome do País é obrigatório.");
    }
}