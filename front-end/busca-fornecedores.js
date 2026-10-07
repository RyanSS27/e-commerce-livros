/*
 * Telas 11.1 (busca) e 11.2 (resultado) do CDU01.
 * A consulta roda na lista local. Novo, Visualizar, Alterar, Inativar e Ativar
 * seguem o passo P2 e as regras de habilitação de P1.3.
 */
(function () {
    function lerParametrosDoFormulario() {
        return {
            codigo: document.getElementById('codigo').value.trim(),
            razaoSocial: document.getElementById('razao-social').value.trim(),
            nomeFantasia: document.getElementById('nome-fantasia').value.trim(),
            cnpj: document.getElementById('cnpj').value.trim(),
            cidade: document.getElementById('cidade').value.trim(),
            estado: document.querySelector('input[name="estado"]').value,
            status: document.querySelector('input[name="status"]').value || 'Todos'
        };
    }

    function parametrosIguais(primeiro, segundo) {
        var chaves = ['codigo', 'razaoSocial', 'nomeFantasia', 'cnpj', 'cidade', 'estado', 'status'];
        var iguais = true;

        chaves.forEach(function (chave) {
            var valorA = (primeiro && primeiro[chave]) || '';
            var valorB = (segundo && segundo[chave]) || '';
            if (valorA !== valorB) {
                iguais = false;
            }
        });

        return iguais;
    }

    function definirTexto(id, valor) {
        var campo = document.getElementById(id);
        var texto = valor || '';
        campo.value = texto;
        campo.setAttribute('value', texto);
    }

    function restaurarParametros(parametros) {
        definirTexto('codigo', parametros.codigo);
        definirTexto('razao-social', parametros.razaoSocial);
        definirTexto('nome-fantasia', parametros.nomeFantasia);
        definirTexto('cnpj', parametros.cnpj);
        definirTexto('cidade', parametros.cidade);
        CadastroFornecedores.definirValorDoSelect('estado', parametros.estado || '');
        CadastroFornecedores.definirValorDoSelect('status', parametros.status || 'Todos');
    }

    function atualizarPainelBusca() {
        var consulta = CadastroFornecedores.lerConsulta();
        var mensagemVazia = document.getElementById('mensagem-sem-resultado');
        var mensagemAlterada = document.getElementById('mensagem-parametros');
        var botaoNovo = document.getElementById('btn-novo');
        var consultaSemRegistro = consulta && consulta.realizada && consulta.codigos.length === 0;
        var parametrosAlterados = consulta && consulta.realizada && consulta.modificada;

        mensagemVazia.hidden = !(consultaSemRegistro && !parametrosAlterados);
        mensagemAlterada.hidden = !parametrosAlterados;

        /* Novo na busca só existe no E3. Se o filtro mudar, ele continua visível e desliga. */
        botaoNovo.hidden = !consultaSemRegistro;
        botaoNovo.disabled = !consultaSemRegistro || parametrosAlterados;
    }

    function aoAlterarParametro() {
        var consulta = CadastroFornecedores.lerConsulta();
        if (!consulta || !consulta.realizada) {
            return;
        }

        var atuais = lerParametrosDoFormulario();
        var modificada = !parametrosIguais(atuais, consulta.parametros);
        CadastroFornecedores.atualizarConsultaModificada(modificada);
        atualizarPainelBusca();
        atualizarAtalhos();
    }

    function montarUrlResultado(parametros) {
        return 'resultado-busca.html?' + CadastroFornecedores.serializarParametros(parametros, false);
    }

    function atualizarAtalhos() {
        var consulta = CadastroFornecedores.lerConsulta();
        var linkBusca = document.getElementById('link-tela-busca');
        var linkResultado = document.getElementById('link-tela-resultado');
        if (!consulta || !consulta.realizada) {
            return;
        }

        var consultaNaUrl = CadastroFornecedores.serializarParametros(consulta.parametros, consulta.modificada);
        if (linkBusca) {
            linkBusca.setAttribute('href', 'form-busca.html?' + consultaNaUrl);
        }
        if (linkResultado) {
            linkResultado.setAttribute('href', 'resultado-busca.html?' + consultaNaUrl);
        }
    }

    function irParaInclusao() {
        var consulta = CadastroFornecedores.lerConsulta();
        if (!consulta || !consulta.parametros) {
            window.location.href = 'form-fornecedores.html';
            return;
        }

        var params = new URLSearchParams(CadastroFornecedores.serializarParametros(consulta.parametros, false));
        params.set('origem', document.body.getAttribute('data-tela') === 'busca' ? 'busca' : 'resultado');
        window.location.href = 'form-fornecedores.html?' + params.toString();
    }

    function aoBuscar(evento) {
        evento.preventDefault();

        var parametros = lerParametrosDoFormulario();
        if (!parametros.status) {
            return;
        }

        var encontrados = CadastroFornecedores.filtrarFornecedores(parametros);
        CadastroFornecedores.gravarConsulta(parametros, encontrados.map(function (fornecedor) {
            return fornecedor.codigo;
        }));

        /* E3: a mensagem fica na própria tela de pesquisa e o Novo é habilitado. */
        if (encontrados.length === 0) {
            atualizarPainelBusca();
            atualizarAtalhos();
            return;
        }

        window.location.href = montarUrlResultado(parametros);
    }

    function iniciarBusca() {
        absorverConsultaDaUrl();

        var consulta = CadastroFornecedores.lerConsulta();
        if (consulta && consulta.parametros) {
            restaurarParametros(consulta.parametros);
        }

        atualizarPainelBusca();
        atualizarAtalhos();

        var formulario = document.getElementById('form-busca');
        formulario.addEventListener('input', aoAlterarParametro);
        formulario.addEventListener('change', aoAlterarParametro);
        formulario.addEventListener('submit', aoBuscar);
        document.getElementById('btn-novo').addEventListener('click', irParaInclusao);
    }

    function escaparTexto(texto) {
        return String(texto == null ? '' : texto)
            .replace(/&/g, '&amp;')
            .replace(/</g, '&lt;')
            .replace(/>/g, '&gt;')
            .replace(/"/g, '&quot;');
    }

    function absorverConsultaDaUrl() {
        var dadosUrl = CadastroFornecedores.lerParametrosDaUrl(window.location.search);
        if (!dadosUrl) {
            return;
        }

        var parametros = dadosUrl.parametros;
        var encontrados = CadastroFornecedores.filtrarFornecedores(parametros);
        var atual = CadastroFornecedores.lerConsulta();
        var mesmaBusca = atual && atual.realizada && parametrosIguais(atual.parametros, parametros);
        var selecionado = mesmaBusca ? atual.selecionado : null;

        CadastroFornecedores.gravarConsulta(parametros, encontrados.map(function (fornecedor) {
            return fornecedor.codigo;
        }), dadosUrl.modificada);

        if (selecionado) {
            CadastroFornecedores.salvarFornecedorSelecionado(selecionado);
        }
    }

    function atualizarBotoes(fornecedor) {
        var consulta = CadastroFornecedores.lerConsulta();
        var consultaPronta = consulta && consulta.realizada && !consulta.modificada;
        var selecionado = Boolean(fornecedor);

        document.getElementById('btn-novo').disabled = !consultaPronta;
        document.getElementById('btn-visualizar').disabled = !selecionado;
        document.getElementById('btn-alterar').disabled = !selecionado;
        document.getElementById('btn-inativar').disabled = !(selecionado && fornecedor.status === 'Ativo');
        document.getElementById('btn-ativar').disabled = !(selecionado && fornecedor.status === 'Inativo');

        var mensagemAlterada = document.getElementById('mensagem-parametros');
        var mensagemSemConsulta = document.getElementById('mensagem-sem-consulta');
        mensagemAlterada.hidden = !(consulta && consulta.realizada && consulta.modificada);
        mensagemSemConsulta.hidden = Boolean(consulta && consulta.realizada);
    }

    function marcarLinhaSelecionada(codigo) {
        document.querySelectorAll('#tbody-resultado tr').forEach(function (linha) {
            var marcada = linha.getAttribute('data-codigo') === codigo;
            linha.classList.toggle('selecionada', marcada);
            linha.setAttribute('aria-selected', marcada ? 'true' : 'false');
        });
    }

    function selecionarFornecedor(codigo) {
        CadastroFornecedores.salvarFornecedorSelecionado(codigo);
        marcarLinhaSelecionada(codigo);
        atualizarBotoes(CadastroFornecedores.obterFornecedorPorCodigo(codigo));
    }

    function renderizarResultado() {
        var consulta = CadastroFornecedores.lerConsulta();
        var corpo = document.getElementById('tbody-resultado');
        corpo.innerHTML = '';

        if (!consulta || !consulta.realizada) {
            atualizarBotoes(null);
            return;
        }

        var fornecedores = CadastroFornecedores.listarFornecedoresPorCodigos(consulta.codigos);
        var selecionado = consulta.selecionado;

        fornecedores.forEach(function (fornecedor) {
            var linha = document.createElement('tr');
            linha.setAttribute('data-codigo', fornecedor.codigo);
            linha.setAttribute('tabindex', '0');
            linha.setAttribute('aria-selected', 'false');
            linha.innerHTML =
                '<td>' + escaparTexto(fornecedor.codigo) + '</td>' +
                '<td>' + escaparTexto(fornecedor.razaoSocial) + '</td>' +
                '<td>' + escaparTexto(fornecedor.nomeFantasia) + '</td>' +
                '<td>' + escaparTexto(fornecedor.cnpj) + '</td>' +
                '<td>' + escaparTexto(fornecedor.endereco.cidade) + '</td>' +
                '<td>' + escaparTexto(CadastroFornecedores.nomeDoEstado(fornecedor.endereco.estado)) + '</td>' +
                '<td>' + escaparTexto(fornecedor.status) + '</td>';

            linha.addEventListener('click', function () {
                selecionarFornecedor(fornecedor.codigo);
            });
            linha.addEventListener('keydown', function (evento) {
                if (evento.key === 'Enter' || evento.key === ' ') {
                    evento.preventDefault();
                    selecionarFornecedor(fornecedor.codigo);
                }
            });

            corpo.appendChild(linha);
        });

        if (selecionado) {
            marcarLinhaSelecionada(selecionado);
            atualizarBotoes(CadastroFornecedores.obterFornecedorPorCodigo(selecionado));
            return;
        }

        atualizarBotoes(null);
    }

    function irParaManutencao(acao) {
        var consulta = CadastroFornecedores.lerConsulta();
        if (!consulta || !consulta.selecionado) {
            return;
        }

        var fornecedor = CadastroFornecedores.obterFornecedorPorCodigo(consulta.selecionado);
        if (!fornecedor) {
            return;
        }

        var codigo = encodeURIComponent(fornecedor.codigo);
        var complemento = '';
        if (consulta && consulta.parametros) {
            var paramsConsulta = new URLSearchParams(CadastroFornecedores.serializarParametros(consulta.parametros, consulta.modificada));
            paramsConsulta.set('origem', 'resultado');
            complemento = '&' + paramsConsulta.toString();
        }

        if (acao === 'visualizar') {
            window.location.href = 'form-fornecedores.html?modo=visualizar&codigo=' + codigo + complemento;
            return;
        }

        if (acao === 'alterar') {
            window.location.href = 'form-fornecedores.html?modo=alterar&codigo=' + codigo + complemento;
            return;
        }

        if (acao === 'inativar' && fornecedor.status === 'Ativo') {
            window.location.href = 'alterar-fornecedor.html?modo=inativar&codigo=' + codigo + complemento;
            return;
        }

        if (acao === 'ativar' && fornecedor.status === 'Inativo') {
            window.location.href = 'alterar-fornecedor.html?modo=ativar&codigo=' + codigo + complemento;
        }
    }

    function ligarBotoesResultado() {
        document.getElementById('btn-novo').addEventListener('click', function () {
            if (document.getElementById('btn-novo').disabled) {
                return;
            }
            irParaInclusao();
        });
        document.getElementById('btn-visualizar').addEventListener('click', function () {
            irParaManutencao('visualizar');
        });
        document.getElementById('btn-alterar').addEventListener('click', function () {
            irParaManutencao('alterar');
        });
        document.getElementById('btn-inativar').addEventListener('click', function () {
            irParaManutencao('inativar');
        });
        document.getElementById('btn-ativar').addEventListener('click', function () {
            irParaManutencao('ativar');
        });
    }

    function iniciarResultado() {
        absorverConsultaDaUrl();

        var consulta = CadastroFornecedores.lerConsulta();
        if (consulta && consulta.realizada && consulta.codigos.length === 0) {
            window.location.replace('form-busca.html?' + CadastroFornecedores.serializarParametros(consulta.parametros, consulta.modificada));
            return;
        }

        ligarBotoesResultado();
        renderizarResultado();
        atualizarAtalhos();
    }

    document.addEventListener('DOMContentLoaded', function () {
        var tela = document.body.getAttribute('data-tela');
        if (tela === 'busca') {
            iniciarBusca();
        }
        if (tela === 'resultado') {
            iniciarResultado();
        }
    });
})();
