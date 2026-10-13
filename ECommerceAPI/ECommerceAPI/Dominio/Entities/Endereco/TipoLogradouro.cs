using ECommerceAPI.Dominio.ExcecoesDominio;

namespace ECommerceAPI.Dominio.Entities.Endereco;

public class TipoLogradouro
{
    public int Id { get; private set; }
    public string Nome { get; private set; } = string.Empty;

    protected TipoLogradouro() { }

    public TipoLogradouro(int id, string nome)
    {
        ValidarId(id);
        ValidarNome(nome);

        Id = id;
        Nome = nome.Trim();
    }

    public static void ValidarId(int id)
    {
        if (id <= 0)
            throw new ExcecaoDominio("O Tipo de Logradouro selecionado é inválido (ex: Rua, Avenida, Alameda).");
    }

    public static void ValidarNome(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ExcecaoDominio("O nome do Tipo de Logradouro é obrigatório.");
    }
}