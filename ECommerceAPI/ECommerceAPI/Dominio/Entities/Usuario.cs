using ECommerceAPI.Dominio.ExcecoesDominio;

namespace ECommerceAPI.Dominio.Entities;

public class Usuario
{
    public int Id { get; private set; }
    public string Nome { get; private set; } = string.Empty;

    protected Usuario() { }

    public Usuario(int id, string nome)
    {
        ValidarId(id);
        ValidarNome(nome);

        Id = id;
        Nome = nome.Trim();
    }

    public static void ValidarId(int id)
    {
        if (id <= 0)
            throw new ExcecaoDominio("O Usuário informado é inválido. É necessário um usuário autenticado válido para registrar a operação.");
    }

    public static void ValidarNome(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ExcecaoDominio("O nome do Usuário responsável é obrigatório.");
    }
}