using System.Text.Json;
using ECommerceAPI.Aplicacao.Dtos;
using ECommerceAPI.Aplicacao.Implementacoes.Validacoes;
using ECommerceAPI.Aplicacao.Interfaces;
using ECommerceAPI.Dominio.Comum;
using ECommerceAPI.Dominio.Entities;
using ECommerceAPI.Dominio.Enums;

namespace ECommerceAPI.Aplicacao.Implementacoes.Fachadas;

public sealed class FornecedorFacade : IFachada<Fornecedor>
{
    private const int UsuarioPadraoId = 1;

    private readonly IDAO<Fornecedor> _fornecedorDao;
    private readonly IDAO<RegistroAlteracoesAuditoria> _auditoriaDao;
    private readonly IDAO<Categoria> _categoriaDao;
    private readonly IDAO<Usuario> _usuarioDao;
    private readonly IReadOnlyList<IStrategy> _regrasSalvar;
    private readonly IReadOnlyList<IStrategy> _regrasAlterar;
    private readonly IReadOnlyList<IStrategy> _regrasMovimentacaoStatus;

    public FornecedorFacade(
        IDAO<Fornecedor> fornecedorDao,
        IDAO<RegistroAlteracoesAuditoria> auditoriaDao,
        IDAO<Categoria> categoriaDao,
        IDAO<Usuario> usuarioDao,
        ValidarDadosObrigatoriosFornecedor validarDadosObrigatorios,
        ValidarCnpj validarCnpj,
        ValidarEmail validarEmail,
        ValidarTelefones validarTelefones,
        ValidarEnderecoFornecedor validarEndereco,
        ValidarCnpjUnico validarCnpjUnico,
        ValidarMovimentacaoStatus validarMovimentacaoStatus,
        DefinirStatusAtivo definirStatusAtivo,
        ComplementarDataCadastro complementarDataCadastro)
    {
        _fornecedorDao = fornecedorDao;
        _auditoriaDao = auditoriaDao;
        _categoriaDao = categoriaDao;
        _usuarioDao = usuarioDao;

        _regrasSalvar =
        [
            validarDadosObrigatorios,
            validarCnpj,
            validarEmail,
            validarTelefones,
            validarEndereco,
            validarCnpjUnico,
            definirStatusAtivo,
            complementarDataCadastro
        ];

        _regrasAlterar =
        [
            validarDadosObrigatorios,
            validarCnpj,
            validarEmail,
            validarTelefones,
            validarEndereco,
            validarCnpjUnico
        ];

        _regrasMovimentacaoStatus =
        [
            validarMovimentacaoStatus
        ];
    }

    public async Task<Resultado<Fornecedor>> SalvarAsync(Fornecedor fornecedor, int? usuarioId)
    {
        var resultado = new Resultado<Fornecedor>();

        var usuario = await ObterUsuarioAutorizadoAsync(usuarioId, "FORNECEDOR_INCLUIR", "Usuário sem permissão para incluir fornecedores.", resultado);
        if (usuario is null)
        {
            return resultado;
        }

        await ExecutarStrategiesAsync(fornecedor, _regrasSalvar, resultado);
        if (resultado.TemErro())
        {
            return resultado;
        }

        try
        {
            await _fornecedorDao.IniciarTransacaoAsync();
            await _fornecedorDao.SalvarAsync(fornecedor);

            var snapshot = JsonSerializer.Serialize(new
            {
                Operacao = "INCLUSAO",
                Depois = CriarSnapshot(fornecedor)
            });
            await RegistrarAuditoriaAsync(fornecedor.Id, snapshot, usuario.Id);

            await _fornecedorDao.ConfirmarTransacaoAsync();
            resultado.AddEntidade(fornecedor);
        }
        catch
        {
            await _fornecedorDao.DesfazerTransacaoAsync();
            resultado.AddMensagem("Não foi possível concluir o cadastro do fornecedor.");
        }

        return resultado;
    }

    public async Task<Resultado<Fornecedor>> AlterarAsync(int id, Fornecedor dadosAtualizados, int? usuarioId)
    {
        var resultado = new Resultado<Fornecedor>();

        var usuario = await ObterUsuarioAutorizadoAsync(usuarioId, "FORNECEDOR_ALTERAR", "Usuário sem permissão para alterar fornecedores.", resultado);
        if (usuario is null)
        {
            return resultado;
        }

        var fornecedor = await _fornecedorDao.ObterPorIdAsync(id);
        if (fornecedor is null)
        {
            resultado.AddMensagem("Fornecedor não encontrado.");
            return resultado;
        }

        var antes = CriarSnapshot(fornecedor);

        fornecedor.AtualizarDadosCadastrais(
            dadosAtualizados.RazaoSocial,
            dadosAtualizados.NomeFantasia,
            dadosAtualizados.Cnpj,
            dadosAtualizados.Email,
            dadosAtualizados.Endereco,
            dadosAtualizados.Telefones);

        await ExecutarStrategiesAsync(fornecedor, _regrasAlterar, resultado);
        if (resultado.TemErro())
        {
            return resultado;
        }

        try
        {
            await _fornecedorDao.IniciarTransacaoAsync();
            await _fornecedorDao.AlterarAsync(fornecedor);

            var snapshot = JsonSerializer.Serialize(new
            {
                Operacao = "ALTERACAO",
                Antes = antes,
                Depois = CriarSnapshot(fornecedor)
            });
            await RegistrarAuditoriaAsync(fornecedor.Id, snapshot, usuario.Id);

            await _fornecedorDao.ConfirmarTransacaoAsync();
            resultado.AddEntidade(fornecedor);
        }
        catch
        {
            await _fornecedorDao.DesfazerTransacaoAsync();
            resultado.AddMensagem("Não foi possível concluir a alteração do fornecedor.");
        }

        return resultado;
    }

    public Task<Resultado<Fornecedor>> InativarAsync(int id, int categoriaId, string justificativa, int? usuarioId)
    {
        return AlterarStatusAsync(
            id,
            TipoMovimentacaoStatus.Inativacao,
            "FORNECEDOR_INATIVAR",
            categoriaId,
            justificativa,
            usuarioId);
    }

    public Task<Resultado<Fornecedor>> AtivarAsync(int id, int categoriaId, string justificativa, int? usuarioId)
    {
        return AlterarStatusAsync(
            id,
            TipoMovimentacaoStatus.Ativacao,
            "FORNECEDOR_ATIVAR",
            categoriaId,
            justificativa,
            usuarioId);
    }

    public async Task<Resultado<Fornecedor>> ConsultarAsync(Filtro filtro, int? usuarioId)
    {
        var resultado = new Resultado<Fornecedor>();

        var usuario = await ObterUsuarioAutorizadoAsync(usuarioId, "FORNECEDOR_CONSULTAR", "Usuário sem permissão para consultar fornecedores.", resultado);
        if (usuario is null)
        {
            return resultado;
        }

        var lista = await _fornecedorDao.ConsultarAsync(filtro);
        resultado.AddEntidades(lista);
        return resultado;
    }

    public async Task<Resultado<Fornecedor>> VisualizarAsync(int id, int? usuarioId)
    {
        var resultado = new Resultado<Fornecedor>();

        var usuario = await ObterUsuarioAutorizadoAsync(usuarioId, "FORNECEDOR_CONSULTAR", "Usuário sem permissão para visualizar fornecedores.", resultado);
        if (usuario is null)
        {
            return resultado;
        }

        var fornecedor = await _fornecedorDao.ObterPorIdAsync(id);
        if (fornecedor is null)
        {
            resultado.AddMensagem("Fornecedor não encontrado.");
            return resultado;
        }

        resultado.AddEntidade(fornecedor);
        return resultado;
    }

    private async Task<Usuario?> ObterUsuarioAutorizadoAsync(
        int? usuarioId,
        string permissaoNecessaria,
        string mensagemNegada,
        Resultado<Fornecedor> resultado)
    {
        int idResolvido = usuarioId ?? UsuarioPadraoId;
        var usuario = await _usuarioDao.ObterPorIdAsync(idResolvido);

        if (usuario is null)
        {
            resultado.AddMensagem("Usuário responsável não encontrado.");
            return null;
        }

        if (!usuario.PossuiPermissao(permissaoNecessaria))
        {
            resultado.AddMensagem(mensagemNegada);
            return null;
        }

        return usuario;
    }

    private async Task<Resultado<Fornecedor>> AlterarStatusAsync(
        int id,
        TipoMovimentacaoStatus tipo,
        string permissaoNecessaria,
        int categoriaId,
        string justificativa,
        int? usuarioId)
    {
        var resultado = new Resultado<Fornecedor>();

        var usuario = await ObterUsuarioAutorizadoAsync(usuarioId, permissaoNecessaria, "Usuário sem permissão para executar esta operação.", resultado);
        if (usuario is null)
        {
            return resultado;
        }

        var fornecedor = await _fornecedorDao.ObterPorIdAsync(id);
        if (fornecedor is null)
        {
            resultado.AddMensagem("Fornecedor não encontrado.");
            return resultado;
        }

        var categoria = await _categoriaDao.ObterPorIdAsync(categoriaId);
        fornecedor.DefinirMovimentacaoPendente(tipo, categoria, justificativa);

        await ExecutarStrategiesAsync(fornecedor, _regrasMovimentacaoStatus, resultado);
        if (resultado.TemErro())
        {
            return resultado;
        }

        var antes = CriarSnapshot(fornecedor);

        if (tipo == TipoMovimentacaoStatus.Inativacao)
        {
            fornecedor.Inativar(categoriaId, justificativa, usuario.Id);
        }
        else
        {
            fornecedor.Ativar(categoriaId, justificativa, usuario.Id);
        }

        try
        {
            await _fornecedorDao.IniciarTransacaoAsync();
            await _fornecedorDao.AlterarAsync(fornecedor);

            var snapshot = JsonSerializer.Serialize(new
            {
                Operacao = tipo.ToString().ToUpperInvariant(),
                Antes = antes,
                Depois = CriarSnapshot(fornecedor),
                CategoriaId = categoriaId,
                Justificativa = justificativa.Trim()
            });
            await RegistrarAuditoriaAsync(fornecedor.Id, snapshot, usuario.Id);

            await _fornecedorDao.ConfirmarTransacaoAsync();
            resultado.AddEntidade(fornecedor);
        }
        catch
        {
            await _fornecedorDao.DesfazerTransacaoAsync();
            resultado.AddMensagem("Não foi possível concluir a movimentação de status do fornecedor.");
        }

        return resultado;
    }

    private static async Task ExecutarStrategiesAsync(
        EntidadeDominio entidade,
        IEnumerable<IStrategy> strategies,
        Resultado<Fornecedor> resultado)
    {
        foreach (var strategy in strategies)
        {
            var erro = await strategy.ProcessarAsync(entidade);
            if (!string.IsNullOrWhiteSpace(erro))
            {
                resultado.AddMensagem(erro);
            }
        }
    }

    private async Task RegistrarAuditoriaAsync(int registroId, string dadosAlterados, int usuarioId)
    {
        var auditoria = new RegistroAlteracoesAuditoria("fornecedores", registroId, dadosAlterados, usuarioId);
        await _auditoriaDao.SalvarAsync(auditoria);
    }

    private static object CriarSnapshot(Fornecedor f)
    {
        var telefonesSnapshot = new List<object>();
        foreach (var t in f.Telefones)
        {
            telefonesSnapshot.Add(new
            {
                t.TipoTelefoneId,
                t.Ddd,
                t.Numero
            });
        }

        object? enderecoSnapshot = null;
        if (f.Endereco is not null)
        {
            enderecoSnapshot = new
            {
                f.Endereco.TipoLogradouroId,
                f.Endereco.Logradouro,
                f.Endereco.Numero,
                f.Endereco.Complemento,
                f.Endereco.Bairro,
                f.Endereco.Cep,
                f.Endereco.Cidade,
                f.Endereco.EstadoId,
                f.Endereco.PaisId
            };
        }

        return new
        {
            f.Id,
            f.RazaoSocial,
            f.NomeFantasia,
            f.Cnpj,
            f.Email,
            Status = f.StatusAtual.ToString(),
            Endereco = enderecoSnapshot,
            Telefones = telefonesSnapshot
        };
    }
}