using ECommerceAPI.Dominio.Entities;

namespace ECommerceAPI.Dominio.Interfaces;

public interface IInativavel
{
    void Inativar(int categoriaId, string justificativa, int usuarioId);
    void Ativar(int categoriaId, string justificativa, int usuarioId);
}