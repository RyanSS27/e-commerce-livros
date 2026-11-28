using ECommerceAPI.Dominio.Comum;
using ECommerceAPI.Dominio.Enums;

namespace ECommerceAPI.Dominio.Entities;

public sealed class HistoricoStatus : EntidadeAuditavel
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
        int categoriaId,
        string justificativa,
        int usuarioId)
    {
        FornecedorId = fornecedorId;
        TipoEvento = tipoEvento;
        CategoriaId = categoriaId;
        Justificativa = justificativa?.Trim() ?? string.Empty;
        UsuarioId = usuarioId;
        DtCadastro = DateTime.UtcNow;
    }
}