using ECommerceAPI.Dominio.ExcecoesDominio;

namespace ECommerceAPI.Dominio.Entities;

public class RegistroAlteracoesAuditoria
{
    public int Id { get; private set; }
    public string NomeTabela { get; private set; } = string.Empty;
    public int RegistroId { get; private set; }
    public string DadosAlterados { get; private set; } = string.Empty;
    public DateTime DataHora { get; private set; }
    public Usuario UsuarioResponsavel { get; private set; } = null!;

    protected RegistroAlteracoesAuditoria() { }

    public RegistroAlteracoesAuditoria(
        string nomeTabela,
        int registroId,
        string dadosAlterados,
        Usuario usuarioResponsavel)
    {
        ValidarNomeTabela(nomeTabela);
        ValidarRegistroId(registroId);
        ValidarDadosAlterados(dadosAlterados);
        ValidarUsuarioResponsavel(usuarioResponsavel);

        NomeTabela = nomeTabela.Trim().ToUpper();
        RegistroId = registroId;
        DadosAlterados = dadosAlterados.Trim();
        UsuarioResponsavel = usuarioResponsavel;
        DataHora = DateTime.Now;
    }

    public static void ValidarNomeTabela(string nomeTabela)
    {
        if (string.IsNullOrWhiteSpace(nomeTabela))
            throw new ExcecaoDominio("O Nome da Tabela auditada é obrigatório.");
    }

    public static void ValidarRegistroId(int registroId)
    {
        if (registroId <= 0)
            throw new ExcecaoDominio("O ID do registro auditado é inválido.");
    }

    public static void ValidarDadosAlterados(string dadosAlterados)
    {
        if (string.IsNullOrWhiteSpace(dadosAlterados))
            throw new ExcecaoDominio("O payload com os dados alterados (JSON) é obrigatório para manter o registro de auditoria.");
    }

    public static void ValidarUsuarioResponsavel(Usuario usuarioResponsavel)
    {
        if (usuarioResponsavel == null)
            throw new ExcecaoDominio("O Usuário responsável pela alteração é obrigatório no log de auditoria.");
    }
}