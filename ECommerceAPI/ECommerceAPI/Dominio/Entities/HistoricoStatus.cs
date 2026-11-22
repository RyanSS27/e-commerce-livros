using ECommerceAPI.Dominio.Comum;
using ECommerceAPI.Dominio.Enums;

namespace ECommerceAPI.Dominio.Entities;

public sealed class HistoricoStatus : EntidadeDominio
{
    public int FornecedorId { get; private set; }
    public TipoMovimentacaoStatus TipoEvento { get; private set; }
    public int CategoriaId { get; private set; }
    public Categoria? Categoria { get; private set; }
    public string Justificativa { get; private set; } = string.Empty;
    public int UsuarioId { get; private set; }
    public Usuario? Usuario { get; private set; }

    private HistoricoStatus() { }

    internal HistoricoStatus(
        int fornecedorId,
        TipoMovimentacaoStatus tipoEvento,
        Categoria categoria,
        string justificativa,
        Usuario usuario)
    {
        FornecedorId = fornecedorId;
        TipoEvento = tipoEvento;
        CategoriaId = categoria.Id;
        Categoria = categoria;
        Justificativa = justificativa.Trim();
        UsuarioId = usuario.Id;
        Usuario = usuario;
        DtCadastro = DateTime.UtcNow;
    }
}