using ECommerceAPI.Dominio.ExcecoesDominio;

namespace ECommerceAPI.Dominio.Entities.Telefone;

public class TipoTelefone
{
    public int Id { get; private set; }
    public string Nome { get; private set; } = string.Empty;

    protected TipoTelefone() { }

    public TipoTelefone(int id, string nome)
    {
        ValidarId(id);
        ValidarNome(nome);

        Id = id;
        Nome = nome.Trim();
    }

    public static void ValidarId(int id)
    {
        if (id <= 0)
            throw new ExcecaoDominio("O Tipo de Telefone selecionado é inválido. Selecione uma opção válida da lista (ex: Comercial, Celular, Residencial).");
    }

    public static void ValidarNome(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ExcecaoDominio("O nome do Tipo de Telefone é obrigatório.");
    }
}