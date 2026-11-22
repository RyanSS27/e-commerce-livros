using ECommerceAPI.Dominio.Comum;
using ECommerceAPI.Dominio.Entities.Enderecos;
using ECommerceAPI.Dominio.Entities.Telefones;
using ECommerceAPI.Dominio.Enums;
using ECommerceAPI.Dominio.Interfaces;

namespace ECommerceAPI.Dominio.Entities;

public sealed class Fornecedor : EntidadeDominio, IInativavel
{
    private readonly List<Telefone> _telefones = [];
    private readonly List<HistoricoStatus> _historicosStatus = [];

    public string RazaoSocial { get; private set; } = string.Empty;
    public string NomeFantasia { get; private set; } = string.Empty;
    public string Cnpj { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public StatusFornecedor StatusAtual { get; private set; }
    public EnderecoFornecedor Endereco { get; private set; } = null!;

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
        RazaoSocial = razaoSocial.Trim();
        NomeFantasia = nomeFantasia.Trim();
        Cnpj = cnpj.Trim();
        Email = email.Trim();
        Endereco = endereco;
        _telefones.AddRange(telefones);
    }

    // Usado pela Strategy DefinirStatusAtivo no fluxo de inclusão (P8.2)
    public void DefinirStatusInicialAtivo() => StatusAtual = StatusFornecedor.Ativo;

    // Preserva o Id e o StatusAtual conforme regra do fluxo A3.1 e P8.2
    public void AtualizarDadosCadastrais(
        string razaoSocial,
        string nomeFantasia,
        string cnpj,
        string email,
        EnderecoFornecedor novoEndereco,
        IEnumerable<Telefone> novosTelefones)
    {
        RazaoSocial = razaoSocial.Trim();
        NomeFantasia = nomeFantasia.Trim();
        Cnpj = cnpj.Trim();
        Email = email.Trim();
        Endereco = novoEndereco;

        _telefones.Clear();
        _telefones.AddRange(novosTelefones);
    }

    public void Inativar(Categoria categoria, string justificativa, Usuario usuario)
    {
        StatusAtual = StatusFornecedor.Inativo;
        _historicosStatus.Add(new HistoricoStatus(Id, TipoMovimentacaoStatus.Inativacao, categoria, justificativa, usuario));
    }

    public void Ativar(Categoria categoria, string justificativa, Usuario usuario)
    {
        StatusAtual = StatusFornecedor.Ativo;
        _historicosStatus.Add(new HistoricoStatus(Id, TipoMovimentacaoStatus.Ativacao, categoria, justificativa, usuario));
    }

    // Regra RN0086: somente fornecedores ativos podem entrar em estoque (RN0050)
    public bool PodeFornecer() => StatusAtual == StatusFornecedor.Ativo;
}