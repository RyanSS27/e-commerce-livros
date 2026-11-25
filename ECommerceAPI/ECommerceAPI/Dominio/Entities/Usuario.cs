using ECommerceAPI.Dominio.Comum;

namespace ECommerceAPI.Dominio.Entities;

public sealed class Usuario : EntidadeAuditavel
{
    public string Nome { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string Perfil { get; private set; } = string.Empty;
    public IReadOnlyList<string> Permissoes { get; private set; } = [];

    private Usuario() { }

    public Usuario(int id, string nome, string email, string perfil, IReadOnlyList<string> permissoes)
    {
        Id = id;
        Nome = nome;
        Email = email;
        Perfil = perfil;
        Permissoes = permissoes;
    }

    public bool PossuiPermissao(string permissao) =>
        Permissoes.Contains(permissao, StringComparer.OrdinalIgnoreCase);
}