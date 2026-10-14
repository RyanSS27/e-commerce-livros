using ECommerceAPI.Dominio.Entities;

namespace ECommerceAPI.Dominio.Entities;

public interface IInativavel
{
    bool IsAtivo { get; }
    void Inativar(Categoria categoria, string justificativa, Usuario usuario);
    void Ativar(Categoria categoria, string justificativa, Usuario usuario);
}