using ECommerceAPI.Dominio.Entities.Telefone;
using ECommerceAPI.Dominio.ExcecoesDominio;

namespace ECommerceAPI.Dominio.Entities;

public class HistoricoStatus
{
    public int Id { get; private set; }
    public int FornecedorId { get; private set; }
    public string TipoEvento { get; private set; } = string.Empty; // "INATIVACAO" ou "ATIVACAO"
    public Categoria Categoria { get; private set; } = null!;
    public string Justificativa { get; private set; } = string.Empty;
    public DateTime DataHora { get; private set; }
    public Usuario UsuarioResponsavel { get; private set; } = null!;

    protected HistoricoStatus() { }

    public HistoricoStatus(
        int fornecedorId,
        string tipoEvento,
        Categoria categoria,
        string justificativa,
        Usuario usuarioResponsavel)
    {
        ValidarFornecedorId(fornecedorId);
        ValidarTipoEvento(tipoEvento);
        ValidarCategoria(categoria, "FORNECEDOR");
        ValidarJustificativa(justificativa);
        ValidarUsuarioResponsavel(usuarioResponsavel);

        FornecedorId = fornecedorId;
        TipoEvento = tipoEvento.Trim().ToUpper();
        Categoria = categoria;
        Justificativa = justificativa.Trim();
        UsuarioResponsavel = usuarioResponsavel;
        DataHora = DateTime.Now;
    }

    public static void ValidarFornecedorId(int fornecedorId)
    {
        if (fornecedorId <= 0)
            throw new ExcecaoDominio("O histórico de status precisa estar vinculado a um Fornecedor válido.");
    }

    public static void ValidarTipoEvento(string tipoEvento)
    {
        if (string.IsNullOrWhiteSpace(tipoEvento))
            throw new ExcecaoDominio("O Tipo de Evento da alteração de status é obrigatório.");

        string eventoLimpo = tipoEvento.Trim().ToUpper();
        if (eventoLimpo != "INATIVACAO" && eventoLimpo != "ATIVACAO")
            throw new ExcecaoDominio($"O tipo de evento '{tipoEvento}' é inválido. Apenas 'INATIVACAO' ou 'ATIVACAO' são permitidos.");
    }

    public static void ValidarCategoria(Categoria categoria, string contextoEsperado)
    {
        if (categoria == null)
            throw new ExcecaoDominio("A Categoria do motivo é obrigatória. Selecione uma categoria na caixa de seleção.");

        if (categoria.Contexto != contextoEsperado.Trim().ToUpper())
            throw new ExcecaoDominio($"A Categoria '{categoria.Nome}' é inválida para esta operação. Escolha uma categoria referente ao domínio de {contextoEsperado}.");
    }

    public static void ValidarJustificativa(string justificativa)
    {
        if (string.IsNullOrWhiteSpace(justificativa))
            throw new ExcecaoDominio("A Justificativa é obrigatória. Escreva um texto detalhando o motivo da inativação ou ativação.");

        string textoLimpo = justificativa.Trim();
        if (textoLimpo.Length > 255)
            throw new ExcecaoDominio($"A Justificativa excedeu o tamanho máximo permitido de 255 caracteres. Você digitou {textoLimpo.Length} caracteres.");
    }

    public static void ValidarUsuarioResponsavel(Usuario usuarioResponsavel)
    {
        if (usuarioResponsavel == null)
            throw new ExcecaoDominio("O Usuário responsável é obrigatório. Não foi possível identificar o usuário logado que executou esta ação.");
    }
}