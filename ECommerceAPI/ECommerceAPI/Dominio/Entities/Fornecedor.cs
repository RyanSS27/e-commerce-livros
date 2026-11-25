using ECommerceAPI.Dominio.Comum;
using ECommerceAPI.Dominio.Entities.Contatos;
using ECommerceAPI.Dominio.Entities.Enderecos;
using ECommerceAPI.Dominio.Enums;
using ECommerceAPI.Dominio.Interfaces;

namespace ECommerceAPI.Dominio.Entities;

public sealed class Fornecedor : EntidadeAuditavel, IInativavel
{
    private readonly List<Telefone> _telefones = [];
    private readonly List<HistoricoStatus> _historicosStatus = [];

    public string RazaoSocial { get; private set; } = string.Empty;
    public string NomeFantasia { get; private set; } = string.Empty;
    public string Cnpj { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public StatusFornecedor StatusAtual { get; private set; }
    public EnderecoFornecedor Endereco { get; private set; } = null!;

    // Propriedade transitória (ignorar no EF Core) usada pela Strategy antes de efetivar a mudança de status
    public MovimentacaoStatusPendente? MovimentacaoPendente { get; private set; }

    public IReadOnlyCollection<Telefone> Telefones => _telefones.AsReadOnly();
    public IReadOnlyCollection<HistoricoStatus> HistoricosStatus => _historicosStatus.AsReadOnly();

    private Fornecedor() { }

    public Fornecedor(
        string razaoSocial,
        string nomeFantasia,
        string cnpj,
        string email,
        EnderecoFornecedor endereco,
        IEnumerable<Telefone> telefones)
    {
        RazaoSocial = razaoSocial?.Trim() ?? string.Empty;
        NomeFantasia = nomeFantasia?.Trim() ?? string.Empty;
        Cnpj = Normalizador.RemoverMascara(cnpj);
        Email = email?.Trim() ?? string.Empty;
        Endereco = endereco;

        if (telefones is not null)
            _telefones.AddRange(telefones);
    }

    // Usado pela Strategy DefinirStatusAtivo no fluxo de inclusão (P8.2)
    public void DefinirStatusInicialAtivo() => StatusAtual = StatusFornecedor.Ativo;

    // Preserva o Id, o StatusAtual e a instância rastreada de Endereco (fluxo A3.1 e P8.2)
    public void AtualizarDadosCadastrais(
        string razaoSocial,
        string nomeFantasia,
        string cnpj,
        string email,
        EnderecoFornecedor novoEndereco,
        IEnumerable<Telefone> novosTelefones)
    {
        RazaoSocial = razaoSocial?.Trim() ?? string.Empty;
        NomeFantasia = nomeFantasia?.Trim() ?? string.Empty;
        Cnpj = Normalizador.RemoverMascara(cnpj);
        Email = email?.Trim() ?? string.Empty;

        if (Endereco is null)
        {
            Endereco = novoEndereco;
        }
        else if (novoEndereco is not null)
        {
            Endereco.Atualizar(
                novoEndereco.TipoLogradouroId,
                novoEndereco.Logradouro,
                novoEndereco.Numero,
                novoEndereco.Complemento,
                novoEndereco.Bairro,
                novoEndereco.Cep,
                novoEndereco.Cidade,
                novoEndereco.EstadoId,
                novoEndereco.PaisId);
        }

        _telefones.Clear();
        if (novosTelefones is not null)
            _telefones.AddRange(novosTelefones);
    }

    // Prepara os dados para validação da Strategy ValidarMovimentacaoStatus sem alterar StatusAtual
    public void DefinirMovimentacaoPendente(
        TipoMovimentacaoStatus tipo,
        Categoria? categoria,
        string justificativa)
    {
        MovimentacaoPendente = new MovimentacaoStatusPendente(
            tipo,
            categoria,
            justificativa?.Trim() ?? string.Empty);
    }

    public void Inativar(int categoriaId, string justificativa, int usuarioId)
    {
        StatusAtual = StatusFornecedor.Inativo;
        MovimentacaoPendente = null;
        _historicosStatus.Add(new HistoricoStatus(
            Id,
            TipoMovimentacaoStatus.Inativacao,
            categoriaId,
            justificativa,
            usuarioId));
    }

    public void Ativar(int categoriaId, string justificativa, int usuarioId)
    {
        StatusAtual = StatusFornecedor.Ativo;
        MovimentacaoPendente = null;
        _historicosStatus.Add(new HistoricoStatus(
            Id,
            TipoMovimentacaoStatus.Ativacao,
            categoriaId,
            justificativa,
            usuarioId));
    }

    // Regra RN0086: somente fornecedores ativos podem entrar em estoque (RN0050)
    public bool PodeFornecer() => StatusAtual == StatusFornecedor.Ativo;
}