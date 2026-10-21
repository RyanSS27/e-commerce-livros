using System.Text.RegularExpressions;
using ECommerceAPI.Dominio.Entities.Contato;
using ECommerceAPI.Dominio.Entities.Endereco;
using ECommerceAPI.Dominio.ExcecoesDominio;
using ECommerceAPI.Dominio.Interfaces;

namespace ECommerceAPI.Dominio.Entities;

public class Fornecedor : IInativavel
{
    private readonly List<HistoricoStatus> _historicosStatus = new();

    public int Id { get; private set; }
    public string Codigo { get; private set; } = string.Empty;
    public string RazaoSocial { get; private set; } = string.Empty;
    public string NomeFantasia { get; private set; } = string.Empty;
    public string Cnpj { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public bool IsAtivo { get; private set; }
    public Telefone Telefone { get; private set; } = null!;
    public EnderecoFornecedor Endereco { get; private set; } = null!;

    public IReadOnlyCollection<HistoricoStatus> HistoricosStatus => _historicosStatus.AsReadOnly();

    protected Fornecedor() { }

    public Fornecedor(
        string codigo,
        string razaoSocial,
        string nomeFantasia,
        string cnpj,
        string email,
        Telefone telefone,
        EnderecoFornecedor endereco)
    {
        AlterarCodigo(codigo);
        AtualizarDadosCadastrais(razaoSocial, nomeFantasia, cnpj, email, telefone, endereco);
        IsAtivo = true; // Nasce ativo por padrão
    }

    public void AlterarCodigo(string codigo)
    {
        ValidarCodigo(codigo);
        Codigo = codigo.Trim().ToUpper();
    }

    public void AlterarRazaoSocial(string razaoSocial)
    {
        ValidarRazaoSocial(razaoSocial);
        RazaoSocial = razaoSocial.Trim();
    }

    public void AlterarNomeFantasia(string nomeFantasia)
    {
        ValidarNomeFantasia(nomeFantasia);
        NomeFantasia = nomeFantasia.Trim();
    }

    public void AlterarCnpj(string cnpj)
    {
        ValidarCnpj(cnpj);
        Cnpj = ExtrairApenasNumeros(cnpj);
    }

    public void AlterarEmail(string email)
    {
        ValidarEmail(email);
        Email = email.Trim().ToLower();
    }

    public void AlterarTelefone(Telefone telefone)
    {
        ValidarTelefone(telefone);
        Telefone = telefone;
    }

    public void AlterarEndereco(EnderecoFornecedor endereco)
    {
        ValidarEndereco(endereco);
        Endereco = endereco;
    }

    public void AtualizarDadosCadastrais(
        string razaoSocial,
        string nomeFantasia,
        string cnpj,
        string email,
        Telefone telefone,
        EnderecoFornecedor endereco)
    {
        AlterarRazaoSocial(razaoSocial);
        AlterarNomeFantasia(nomeFantasia);
        AlterarCnpj(cnpj);
        AlterarEmail(email);
        AlterarTelefone(telefone);
        AlterarEndereco(endereco);
    }

    public void Inativar(Categoria categoria, string justificativa, Usuario usuario)
    {
        if (!IsAtivo)
            throw new ExcecaoDominio("O Fornecedor já se encontra inativo no sistema.");

        HistoricoStatus.ValidarCategoria(categoria, "FORNECEDOR");
        HistoricoStatus.ValidarJustificativa(justificativa);
        HistoricoStatus.ValidarUsuarioResponsavel(usuario);

        IsAtivo = false;

        var historico = new HistoricoStatus(
            fornecedorId: Id > 0 ? Id : 1,
            tipoEvento: "INATIVACAO",
            categoria: categoria,
            justificativa: justificativa,
            usuarioResponsavel: usuario
        );

        _historicosStatus.Add(historico);
    }

    public void Ativar(Categoria categoria, string justificativa, Usuario usuario)
    {
        if (IsAtivo)
            throw new ExcecaoDominio("O Fornecedor já se encontra ativo no sistema.");

        HistoricoStatus.ValidarCategoria(categoria, "FORNECEDOR");
        HistoricoStatus.ValidarJustificativa(justificativa);
        HistoricoStatus.ValidarUsuarioResponsavel(usuario);

        IsAtivo = true;

        var historico = new HistoricoStatus(
            fornecedorId: Id > 0 ? Id : 1,
            tipoEvento: "ATIVACAO",
            categoria: categoria,
            justificativa: justificativa,
            usuarioResponsavel: usuario
        );

        _historicosStatus.Add(historico);
    }

    public static void ValidarCodigo(string codigo)
    {
        if (string.IsNullOrWhiteSpace(codigo))
            throw new ExcecaoDominio("O Código do Fornecedor é obrigatório.");

        string codigoLimpo = codigo.Trim();
        if (codigoLimpo.Length > 10)
            throw new ExcecaoDominio($"O Código do Fornecedor excede o limite máximo de 10 caracteres. Escreveu {codigoLimpo.Length} caracteres.");
    }

    public static void ValidarRazaoSocial(string razaoSocial)
    {
        if (string.IsNullOrWhiteSpace(razaoSocial))
            throw new ExcecaoDominio("A Razão Social é obrigatória. Informe o nome jurídico oficial da empresa (ex: Leitura Distribuidora Lda).");

        string textoLimpo = razaoSocial.Trim();
        if (textoLimpo.Length > 100)
            throw new ExcecaoDominio($"A Razão Social deve ter no máximo 100 caracteres. Escreveu {textoLimpo.Length} caracteres.");
    }

    public static void ValidarNomeFantasia(string nomeFantasia)
    {
        if (string.IsNullOrWhiteSpace(nomeFantasia))
            throw new ExcecaoDominio("O Nome Fantasia é obrigatório. Informe o nome comercial da empresa (ex: Leitura Livros).");

        string textoLimpo = nomeFantasia.Trim();
        if (textoLimpo.Length > 60)
            throw new ExcecaoDominio($"O Nome Fantasia deve ter no máximo 60 caracteres. Escreveu {textoLimpo.Length} caracteres.");
    }

    public static void ValidarCnpj(string cnpj)
    {
        if (string.IsNullOrWhiteSpace(cnpj))
            throw new ExcecaoDominio("O CNPJ é obrigatório. Digite os 14 números do CNPJ (ex: 11.222.333/0001-44).");

        string apenasNumeros = ExtrairApenasNumeros(cnpj);

        if (apenasNumeros.Length != 14)
            throw new ExcecaoDominio($"O CNPJ '{cnpj}' é inválido. O CNPJ deve conter exatamente 14 dígitos numéricos.");
    }

    public static void ValidarEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ExcecaoDominio("O E-mail é obrigatório. Informe o e-mail de contacto corporativo do fornecedor.");

        string textoLimpo = email.Trim();
        if (textoLimpo.Length > 100)
            throw new ExcecaoDominio($"O E-mail excede o limite máximo de 100 caracteres. Escreveu {textoLimpo.Length} caracteres.");

        string padraoEmail = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
        if (!Regex.IsMatch(textoLimpo, padraoEmail))
            throw new ExcecaoDominio($"O e-mail '{email}' é inválido. O formato correto deve conter o nome do utilizador, o símbolo '@' e o domínio (ex: contacto@fornecedor.pt).");
    }

    public static void ValidarTelefone(Telefone telefone)
    {
        if (telefone == null)
            throw new ExcecaoDominio("O Telefone é obrigatório. Preencha o tipo, indicativo e o número do telefone.");
    }

    public static void ValidarEndereco(EnderecoFornecedor endereco)
    {
        if (endereco == null)
            throw new ExcecaoDominio("O Endereço do fornecedor é obrigatório. Preencha todos os campos do endereço corporativo.");
    }

    private static string ExtrairApenasNumeros(string texto)
    {
        if (string.IsNullOrEmpty(texto))
            return string.Empty;

        return Regex.Replace(texto, @"[^\d]", "");
    }
}