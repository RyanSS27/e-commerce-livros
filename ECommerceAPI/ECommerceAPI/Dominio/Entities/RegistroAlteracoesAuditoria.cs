using ECommerceAPI.Dominio.Comum;

namespace ECommerceAPI.Dominio.Entities;

public sealed class RegistroAlteracoesAuditoria : EntidadeAuditavel
{
    public string NomeTabela { get; private set; } = string.Empty;
    public int RegistroId { get; private set; }
    public string DadosAlterados { get; private set; } = string.Empty;
    public int UsuarioId { get; private set; }
    public Usuario? Usuario { get; private set; }

    private RegistroAlteracoesAuditoria() { }

    public RegistroAlteracoesAuditoria(string nomeTabela, int registroId, string dadosAlterados, int usuarioId)
    {
        NomeTabela = nomeTabela;
        RegistroId = registroId;
        DadosAlterados = dadosAlterados;
        UsuarioId = usuarioId;
        DtCadastro = DateTime.UtcNow;
    }
}