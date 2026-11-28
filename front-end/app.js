/*
 * SCRIPT ÚNICO DO FRONT-END — E-commerce Livros (CDU01)
 * Cada tela informa quem é em <body data-tela="...">: busca, resultado, cadastro ou movimentacao.
 * Ordem dos módulos:
 *   1. Comunicação com a API e utilitários (window.CadastroFornecedores)
 *   2. Select customizado (todas as telas)
 *   3. Busca e Resultado (telas 11.1 e 11.2)
 *   4. Cadastro, Alteração e Visualização (tela 11.3)
 *   5. Inativação e Ativação (tela 11.4)
 */

/* ===================== 1. API E UTILITÁRIOS ===================== */
/*
 * Todas as telas falam com o back-end (ECommerceAPI) por aqui.
 * - Se a página foi aberta pela própria API (http://localhost:5280), usa caminho relativo.
 * - Se foi aberta por outro servidor (Live Server, por exemplo), chama a API na porta 5280.
 * A sessão do navegador guarda só a última consulta, para Cancelar/Voltar
 * retornarem ao resultado com os mesmos filtros (P1.2).
 */
(function () {
    var PORTA_API = '5280';
    var API_BASE = (window.location.port === PORTA_API ? '' : 'http://localhost:' + PORTA_API) + '/api';

    /* Usuário enviado no cabeçalho X-Usuario-Id (1 = Administrador no seed do banco). */
    var USUARIO_ID = '1';

    var CHAVE_SESSAO = 'cdu01-fornecedores';

    /* ---------- Chamadas HTTP ---------- */

    /**
     * Junta as mensagens de erro de validação automática do ASP.NET (ProblemDetails).
     */
    function extrairErrosDeValidacao(json) {
        if (!json) {
            return '';
        }

        var mensagens = [];
        if (json.errors) {
            Object.keys(json.errors).forEach(function (campo) {
                mensagens = mensagens.concat(json.errors[campo]);
            });
        }

        if (mensagens.length === 0 && json.title) {
            mensagens.push(json.title);
        }
        return mensagens.join('\n');
    }

    /**
     * Faz a requisição e devolve os dados já prontos.
     * Entrada: caminho (ex.: '/fornecedores'), método HTTP e corpo opcional.
     * Saída: o campo "dados" quando a resposta é ApiResponse, ou o JSON puro (listas de domínio).
     * Lança Error com a mensagem para exibir ao usuário quando algo falha.
     */
    async function chamarApi(caminho, metodo, corpo) {
        var resposta;
        try {
            resposta = await fetch(API_BASE + caminho, {
                method: metodo || 'GET',
                headers: {
                    'Content-Type': 'application/json',
                    'X-Usuario-Id': USUARIO_ID
                },
                body: corpo ? JSON.stringify(corpo) : undefined
            });
        } catch (erro) {
            throw new Error('Não foi possível conectar à API (' + API_BASE + '). Verifique se o back-end está rodando.');
        }

        var json = null;
        try {
            json = await resposta.json();
        } catch (erro) {
            json = null;
        }

        /* Rotas de fornecedor respondem no formato ApiResponse { sucesso, mensagens, dados }. */
        if (json && typeof json.sucesso === 'boolean') {
            if (!json.sucesso) {
                throw new Error((json.mensagens || []).join('\n') || 'A operação não foi concluída.');
            }
            return json.dados;
        }

        if (!resposta.ok) {
            throw new Error(extrairErrosDeValidacao(json) || 'Erro ' + resposta.status + ' ao chamar a API.');
        }
        return json;
    }

    /* ---------- Fornecedores ---------- */

    function somenteDigitos(valor) {
        return String(valor || '').replace(/\D/g, '');
    }

    /**
     * Converte os filtros da tela para a query da API.
     * Campo vazio não filtra; status "Todos" também não restringe.
     */
    function montarQueryDaBusca(parametros) {
        var dados = parametros || {};
        var query = new URLSearchParams();

        var codigo = somenteDigitos(dados.codigo);
        if (codigo) {
            query.set('codigo', String(parseInt(codigo, 10)));
        }
        if (dados.razaoSocial) {
            query.set('razaoSocial', dados.razaoSocial);
        }
        if (dados.nomeFantasia) {
            query.set('nomeFantasia', dados.nomeFantasia);
        }
        if (somenteDigitos(dados.cnpj)) {
            query.set('cnpj', somenteDigitos(dados.cnpj));
        }
        if (dados.cidade) {
            query.set('cidade', dados.cidade);
        }
        if (dados.estado) {
            query.set('estadoId', dados.estado);
        }
        if (dados.status && dados.status !== 'Todos') {
            query.set('status', dados.status);
        }
        return query.toString();
    }

    async function buscarFornecedores(parametros) {
        var query = montarQueryDaBusca(parametros);
        var lista = await chamarApi('/fornecedores' + (query ? '?' + query : ''));
        return lista || [];
    }

    function obterFornecedor(codigo) {
        return chamarApi('/fornecedores/' + encodeURIComponent(codigo));
    }

    /** Sem código inclui (POST); com código altera (PUT). */
    function salvarFornecedor(corpo, codigo) {
        if (codigo) {
            return chamarApi('/fornecedores/' + encodeURIComponent(codigo), 'PUT', corpo);
        }
        return chamarApi('/fornecedores', 'POST', corpo);
    }

    /** modo: 'inativar' ou 'ativar'. */
    function movimentarStatus(codigo, modo, categoriaId, justificativa) {
        return chamarApi('/fornecedores/' + encodeURIComponent(codigo) + '/' + modo, 'PATCH', {
            categoriaId: categoriaId,
            justificativa: justificativa
        });
    }

    /* ---------- Domínios (listas dos selects) ---------- */

    function listarEstados(paisId) {
        return chamarApi('/dominios/estados' + (paisId ? '?paisId=' + encodeURIComponent(paisId) : ''));
    }

    function listarPaises() {
        return chamarApi('/dominios/paises');
    }

    function listarTiposLogradouro() {
        return chamarApi('/dominios/tipos-logradouro');
    }

    function listarTiposTelefone() {
        return chamarApi('/dominios/tipos-telefone');
    }

    /** tipo: 'Inativacao' ou 'Ativacao' (enum TipoMovimentacaoStatus da API). */
    function listarCategorias(tipo) {
        return chamarApi('/dominios/categorias?tipo=' + encodeURIComponent(tipo));
    }

    /* ---------- Sessão da consulta ---------- */

    function lerSessao() {
        try {
            var json = sessionStorage.getItem(CHAVE_SESSAO);
            var dados = json ? JSON.parse(json) : null;
            if (dados && dados.aplicacao === CHAVE_SESSAO) {
                return dados;
            }
        } catch (erro) {
            /* Sessão corrompida ou indisponível: começa uma nova. */
        }
        return { aplicacao: CHAVE_SESSAO, consulta: null };
    }

    function gravarSessao(sessao) {
        sessao.aplicacao = CHAVE_SESSAO;
        try {
            sessionStorage.setItem(CHAVE_SESSAO, JSON.stringify(sessao));
        } catch (erro) {
            /* Sem sessionStorage, a consulta continua indo pela URL. */
        }
    }

    function lerConsulta() {
        return lerSessao().consulta || null;
    }

    /**
     * Guarda os parâmetros usados no Buscar e os fornecedores devolvidos pela API.
     * Uma consulta nova zera a modificação de parâmetros e a seleção (P1.2 / P1.3).
     */
    function gravarConsulta(parametros, itens, modificada) {
        var sessao = lerSessao();
        sessao.consulta = {
            realizada: true,
            modificada: Boolean(modificada),
            parametros: parametros,
            itens: itens || [],
            selecionado: null
        };
        gravarSessao(sessao);
    }

    /** P1.3: mudar qualquer parâmetro desabilita Novo até a próxima busca. */
    function atualizarConsultaModificada(modificada) {
        var sessao = lerSessao();
        if (!sessao.consulta || !sessao.consulta.realizada) {
            return;
        }
        sessao.consulta.modificada = modificada;
        gravarSessao(sessao);
    }

    function salvarFornecedorSelecionado(codigo) {
        var sessao = lerSessao();
        if (!sessao.consulta) {
            return;
        }
        sessao.consulta.selecionado = codigo;
        gravarSessao(sessao);
    }

    /* ---------- Navegação entre telas ---------- */

    /** Os filtros vão na URL para Voltar/Cancelar reconstruírem a mesma consulta. */
    function serializarParametros(parametros, modificada) {
        var dados = parametros || {};
        var params = new URLSearchParams();
        params.set('consulta', '1');
        params.set('codigo', dados.codigo || '');
        params.set('razaoSocial', dados.razaoSocial || '');
        params.set('nomeFantasia', dados.nomeFantasia || '');
        params.set('cnpj', dados.cnpj || '');
        params.set('cidade', dados.cidade || '');
        params.set('estado', dados.estado || '');
        params.set('status', dados.status || 'Todos');
        if (modificada) {
            params.set('modificada', '1');
        }
        return params.toString();
    }

    function lerParametrosDaUrl(search) {
        var params = new URLSearchParams(search || '');
        if (params.get('consulta') !== '1') {
            return null;
        }

        return {
            modificada: params.get('modificada') === '1',
            parametros: {
                codigo: params.get('codigo') || '',
                razaoSocial: params.get('razaoSocial') || '',
                nomeFantasia: params.get('nomeFantasia') || '',
                cnpj: params.get('cnpj') || '',
                cidade: params.get('cidade') || '',
                estado: params.get('estado') || '',
                status: params.get('status') || 'Todos'
            }
        };
    }

    /**
     * Cancelar e o fim dos fluxos voltam a P1.2: o resultado da última consulta,
     * ou a busca quando ela não devolveu registros (E3).
     */
    function urlDeRetornoDaConsulta() {
        var consulta = lerConsulta();
        if (!consulta || !consulta.realizada) {
            return 'form-busca.html';
        }

        var consultaNaUrl = serializarParametros(consulta.parametros, consulta.modificada);
        if (consulta.itens && consulta.itens.length > 0) {
            return 'resultado-busca.html?' + consultaNaUrl;
        }
        return 'form-busca.html?' + consultaNaUrl;
    }

    /** Volta para a busca ou para o resultado, conforme a tela que abriu o cadastro. */
    function urlDeVoltaDaTela(search) {
        var params = new URLSearchParams(search || '');
        if (!lerParametrosDaUrl(search)) {
            return urlDeRetornoDaConsulta();
        }

        var destino = params.get('origem') === 'busca' ? 'form-busca.html' : 'resultado-busca.html';
        params.delete('modo');
        params.delete('codigo');
        params.delete('origem');
        return destino + '?' + params.toString();
    }

    /* ---------- Formatação e selects ---------- */

    /** O banco guarda o CNPJ só com números; na tela ele aparece com máscara. */
    function formatarCnpj(cnpj) {
        var digitos = somenteDigitos(cnpj);
        if (digitos.length !== 14) {
            return cnpj || '';
        }
        return digitos.replace(/^(\d{2})(\d{3})(\d{3})(\d{4})(\d{2})$/, '$1.$2.$3/$4-$5');
    }

    /**
     * Recria as opções de um select customizado com os itens vindos da API.
     * configuracao: { valor(item), texto(item), opcaoVazia: texto da opção vazia ou null }.
     */
    function preencherOpcoesDoSelect(nome, itens, configuracao) {
        var input = document.querySelector('input[name="' + nome + '"]');
        if (!input) {
            return;
        }

        var lista = input.closest('.custom-select').querySelector('.select-options');
        lista.innerHTML = '';

        if (configuracao.opcaoVazia) {
            var vazia = document.createElement('li');
            vazia.className = 'option';
            vazia.setAttribute('data-value', '');
            vazia.textContent = configuracao.opcaoVazia;
            lista.appendChild(vazia);
        }

        (itens || []).forEach(function (item) {
            var opcao = document.createElement('li');
            opcao.className = 'option';
            opcao.setAttribute('data-value', String(configuracao.valor(item)));
            opcao.textContent = configuracao.texto(item);
            lista.appendChild(opcao);
        });

        definirValorDoSelect(nome, '');
    }

    /** Atualiza o select customizado (texto visível + input oculto). */
    function definirValorDoSelect(nome, valor) {
        var input = document.querySelector('input[name="' + nome + '"]');
        if (!input) {
            return;
        }

        var select = input.closest('.custom-select');
        var exibicao = select.querySelector('.select-value');
        var valorNormalizado = valor == null ? '' : String(valor);
        var texto = 'Selecione...';

        select.querySelectorAll('.option').forEach(function (opcao) {
            var selecionada = (opcao.getAttribute('data-value') || '') === valorNormalizado;
            opcao.classList.toggle('selected', selecionada);
            if (selecionada && valorNormalizado) {
                texto = opcao.textContent.replace(/\s+/g, ' ').trim();
            }
        });

        exibicao.textContent = texto;
        input.value = valorNormalizado;
    }

    window.CadastroFornecedores = {
        buscarFornecedores: buscarFornecedores,
        obterFornecedor: obterFornecedor,
        salvarFornecedor: salvarFornecedor,
        movimentarStatus: movimentarStatus,
        listarEstados: listarEstados,
        listarPaises: listarPaises,
        listarTiposLogradouro: listarTiposLogradouro,
        listarTiposTelefone: listarTiposTelefone,
        listarCategorias: listarCategorias,
        lerConsulta: lerConsulta,
        gravarConsulta: gravarConsulta,
        atualizarConsultaModificada: atualizarConsultaModificada,
        salvarFornecedorSelecionado: salvarFornecedorSelecionado,
        serializarParametros: serializarParametros,
        lerParametrosDaUrl: lerParametrosDaUrl,
        urlDeRetornoDaConsulta: urlDeRetornoDaConsulta,
        urlDeVoltaDaTela: urlDeVoltaDaTela,
        somenteDigitos: somenteDigitos,
        formatarCnpj: formatarCnpj,
        preencherOpcoesDoSelect: preencherOpcoesDoSelect,
        definirValorDoSelect: definirValorDoSelect
    };
})();

/* ===================== 2. SELECT CUSTOMIZADO ===================== */
/*
 * O clique é tratado no próprio select (delegação), porque as opções
 * são criadas depois, quando as listas chegam da API.
 */
document.addEventListener('DOMContentLoaded', function () {
    var selects = document.querySelectorAll('.custom-select');

    function fecharOutros(atual) {
        selects.forEach(function (outro) {
            if (outro !== atual) {
                outro.classList.remove('active');
            }
        });
    }

    function escolherOpcao(select, opcao) {
        var exibicao = select.querySelector('.select-value');
        var inputOculto = select.querySelector('input[type="hidden"]');

        exibicao.textContent = opcao.textContent.replace(/\s+/g, ' ').trim();
        inputOculto.value = opcao.getAttribute('data-value') || '';
        inputOculto.dispatchEvent(new Event('change', { bubbles: true }));

        select.querySelectorAll('.option').forEach(function (item) {
            item.classList.remove('selected');
        });
        opcao.classList.add('selected');
    }

    selects.forEach(function (select) {
        select.addEventListener('click', function (evento) {
            if (select.classList.contains('somente-leitura')) {
                return;
            }

            var opcao = evento.target.closest('.option');
            if (opcao && select.contains(opcao)) {
                if (opcao.classList.contains('disabled')) {
                    return;
                }
                escolherOpcao(select, opcao);
                select.classList.remove('active');
                return;
            }

            fecharOutros(select);
            select.classList.toggle('active');
        });

        select.addEventListener('keydown', function (evento) {
            if (select.classList.contains('somente-leitura')) {
                return;
            }
            if (evento.key === 'Enter' || evento.key === ' ') {
                evento.preventDefault();
                select.click();
            }
        });
    });

    document.addEventListener('click', function (evento) {
        if (!evento.target.closest('.custom-select')) {
            fecharOutros(null);
        }
    });
});

/* ===================== 3. BUSCA E RESULTADO ===================== */
/*
 * Telas 11.1 (busca) e 11.2 (resultado) do CDU01.
 * A consulta roda na API. Novo, Visualizar, Alterar, Inativar e Ativar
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
        return chaves.every(function (chave) {
            var valorA = (primeiro && primeiro[chave]) || '';
            var valorB = (segundo && segundo[chave]) || '';
            return valorA === valorB;
        });
    }

    function definirTexto(id, valor) {
        var campo = document.getElementById(id);
        campo.value = valor || '';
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

    function escaparTexto(texto) {
        return String(texto == null ? '' : texto)
            .replace(/&/g, '&amp;')
            .replace(/</g, '&lt;')
            .replace(/>/g, '&gt;')
            .replace(/"/g, '&quot;');
    }

    /**
     * Refaz na API a consulta recebida (pela URL ou pela sessão).
     * Mantém a linha selecionada quando os filtros são os mesmos da consulta anterior.
     */
    async function absorverConsulta(parametros, modificada) {
        var atual = CadastroFornecedores.lerConsulta();
        var mesmaBusca = atual && atual.realizada && parametrosIguais(atual.parametros, parametros);
        var selecionado = mesmaBusca ? atual.selecionado : null;

        var encontrados = await CadastroFornecedores.buscarFornecedores(parametros);
        CadastroFornecedores.gravarConsulta(parametros, encontrados, modificada);

        if (selecionado) {
            CadastroFornecedores.salvarFornecedorSelecionado(selecionado);
        }
    }

    function atualizarAtalhos() {
        var consulta = CadastroFornecedores.lerConsulta();
        if (!consulta || !consulta.realizada) {
            return;
        }

        var consultaNaUrl = CadastroFornecedores.serializarParametros(consulta.parametros, consulta.modificada);
        var linkBusca = document.getElementById('link-tela-busca');
        var linkResultado = document.getElementById('link-tela-resultado');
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

    /* ---------- Tela de busca ---------- */

    function atualizarPainelBusca() {
        var consulta = CadastroFornecedores.lerConsulta();
        var consultaSemRegistro = Boolean(consulta && consulta.realizada && consulta.itens.length === 0);
        var parametrosAlterados = Boolean(consulta && consulta.realizada && consulta.modificada);
        var botaoNovo = document.getElementById('btn-novo');

        document.getElementById('mensagem-sem-resultado').hidden = !(consultaSemRegistro && !parametrosAlterados);
        document.getElementById('mensagem-parametros').hidden = !parametrosAlterados;

        /* Novo na busca só existe no E3. Se o filtro mudar, ele continua visível e desliga. */
        botaoNovo.hidden = !consultaSemRegistro;
        botaoNovo.disabled = !consultaSemRegistro || parametrosAlterados;
    }

    function aoAlterarParametro() {
        var consulta = CadastroFornecedores.lerConsulta();
        if (!consulta || !consulta.realizada) {
            return;
        }

        var modificada = !parametrosIguais(lerParametrosDoFormulario(), consulta.parametros);
        CadastroFornecedores.atualizarConsultaModificada(modificada);
        atualizarPainelBusca();
        atualizarAtalhos();
    }

    async function aoBuscar(evento) {
        evento.preventDefault();
        var parametros = lerParametrosDoFormulario();
        var encontrados;

        try {
            encontrados = await CadastroFornecedores.buscarFornecedores(parametros);
        } catch (erro) {
            alert(erro.message);
            return;
        }

        CadastroFornecedores.gravarConsulta(parametros, encontrados);

        /* E3: a mensagem fica na própria tela de pesquisa e o Novo é habilitado. */
        if (encontrados.length === 0) {
            atualizarPainelBusca();
            atualizarAtalhos();
            return;
        }

        window.location.href = 'resultado-busca.html?' + CadastroFornecedores.serializarParametros(parametros, false);
    }

    async function iniciarBusca() {
        var formulario = document.getElementById('form-busca');
        formulario.addEventListener('input', aoAlterarParametro);
        formulario.addEventListener('change', aoAlterarParametro);
        formulario.addEventListener('submit', aoBuscar);
        document.getElementById('btn-novo').addEventListener('click', irParaInclusao);

        try {
            var estados = await CadastroFornecedores.listarEstados();
            CadastroFornecedores.preencherOpcoesDoSelect('estado', estados, {
                valor: function (estado) { return estado.id; },
                texto: function (estado) { return estado.nome; },
                opcaoVazia: 'Selecione...'
            });

            var dadosUrl = CadastroFornecedores.lerParametrosDaUrl(window.location.search);
            if (dadosUrl) {
                await absorverConsulta(dadosUrl.parametros, dadosUrl.modificada);
            }
        } catch (erro) {
            alert(erro.message);
        }

        var consulta = CadastroFornecedores.lerConsulta();
        if (consulta && consulta.parametros) {
            restaurarParametros(consulta.parametros);
        }

        atualizarPainelBusca();
        atualizarAtalhos();
    }

    /* ---------- Tela de resultado ---------- */

    function obterDaConsulta(codigo) {
        var consulta = CadastroFornecedores.lerConsulta();
        var itens = (consulta && consulta.itens) || [];
        return itens.find(function (item) {
            return String(item.codigo) === String(codigo);
        }) || null;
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

        document.getElementById('mensagem-parametros').hidden = !(consulta && consulta.realizada && consulta.modificada);
        document.getElementById('mensagem-sem-consulta').hidden = Boolean(consulta && consulta.realizada);
    }

    function marcarLinhaSelecionada(codigo) {
        document.querySelectorAll('#tbody-resultado tr').forEach(function (linha) {
            var marcada = linha.getAttribute('data-codigo') === String(codigo);
            linha.classList.toggle('selecionada', marcada);
            linha.setAttribute('aria-selected', marcada ? 'true' : 'false');
        });
    }

    function selecionarFornecedor(codigo) {
        CadastroFornecedores.salvarFornecedorSelecionado(codigo);
        marcarLinhaSelecionada(codigo);
        atualizarBotoes(obterDaConsulta(codigo));
    }

    function renderizarResultado() {
        var consulta = CadastroFornecedores.lerConsulta();
        var corpo = document.getElementById('tbody-resultado');
        corpo.innerHTML = '';

        if (!consulta || !consulta.realizada) {
            atualizarBotoes(null);
            return;
        }

        consulta.itens.forEach(function (fornecedor) {
            var endereco = fornecedor.endereco || {};
            var linha = document.createElement('tr');
            linha.setAttribute('data-codigo', String(fornecedor.codigo));
            linha.setAttribute('tabindex', '0');
            linha.setAttribute('aria-selected', 'false');
            linha.innerHTML =
                '<td>' + escaparTexto(fornecedor.codigo) + '</td>' +
                '<td>' + escaparTexto(fornecedor.razaoSocial) + '</td>' +
                '<td>' + escaparTexto(fornecedor.nomeFantasia) + '</td>' +
                '<td>' + escaparTexto(CadastroFornecedores.formatarCnpj(fornecedor.cnpj)) + '</td>' +
                '<td>' + escaparTexto(endereco.cidade) + '</td>' +
                '<td>' + escaparTexto(endereco.estadoNome) + '</td>' +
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

        var selecionado = consulta.selecionado ? obterDaConsulta(consulta.selecionado) : null;
        if (selecionado) {
            marcarLinhaSelecionada(selecionado.codigo);
        }
        atualizarBotoes(selecionado);
    }

    function irParaManutencao(acao) {
        var consulta = CadastroFornecedores.lerConsulta();
        var fornecedor = consulta && consulta.selecionado ? obterDaConsulta(consulta.selecionado) : null;
        if (!fornecedor) {
            return;
        }

        var paramsConsulta = new URLSearchParams(CadastroFornecedores.serializarParametros(consulta.parametros, consulta.modificada));
        paramsConsulta.set('origem', 'resultado');
        var complemento = '&codigo=' + encodeURIComponent(fornecedor.codigo) + '&' + paramsConsulta.toString();

        if (acao === 'visualizar' || acao === 'alterar') {
            window.location.href = 'form-fornecedores.html?modo=' + acao + complemento;
            return;
        }
        if (acao === 'inativar' && fornecedor.status === 'Ativo') {
            window.location.href = 'alterar-fornecedor.html?modo=inativar' + complemento;
            return;
        }
        if (acao === 'ativar' && fornecedor.status === 'Inativo') {
            window.location.href = 'alterar-fornecedor.html?modo=ativar' + complemento;
        }
    }

    function ligarBotoesResultado() {
        document.getElementById('btn-novo').addEventListener('click', function () {
            if (!document.getElementById('btn-novo').disabled) {
                irParaInclusao();
            }
        });
        ['visualizar', 'alterar', 'inativar', 'ativar'].forEach(function (acao) {
            document.getElementById('btn-' + acao).addEventListener('click', function () {
                irParaManutencao(acao);
            });
        });
    }

    async function iniciarResultado() {
        ligarBotoesResultado();

        /* A consulta é sempre refeita na API para mostrar os dados atualizados após alterações. */
        var dadosUrl = CadastroFornecedores.lerParametrosDaUrl(window.location.search);
        var consulta = CadastroFornecedores.lerConsulta();
        var parametros = null;
        var modificada = false;

        if (dadosUrl) {
            parametros = dadosUrl.parametros;
            modificada = dadosUrl.modificada;
        } else if (consulta && consulta.realizada) {
            parametros = consulta.parametros;
            modificada = consulta.modificada;
        }

        if (parametros) {
            try {
                await absorverConsulta(parametros, modificada);
            } catch (erro) {
                alert(erro.message);
            }
        }

        consulta = CadastroFornecedores.lerConsulta();
        if (consulta && consulta.realizada && consulta.itens.length === 0) {
            window.location.replace('form-busca.html?' + CadastroFornecedores.serializarParametros(consulta.parametros, consulta.modificada));
            return;
        }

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

/* ===================== 4. CADASTRO / ALTERAÇÃO / VISUALIZAÇÃO ===================== */
/*
 * A tela de cadastro atende inclusão (P4), alteração (A3)
 * e visualização somente leitura (A1), conforme o modo recebido da busca.
 * Os selects guardam os IDs dos domínios, que é o que a API espera.
 */
(function () {
    /* Fornecedor aberto em alteração/visualização; null na inclusão. */
    var fornecedorCarregado = null;

    var SELECTS_OBRIGATORIOS = [
        { nome: 'tipoTelefone', rotulo: 'Tipo de telefone' },
        { nome: 'tipoLogradouro', rotulo: 'Tipo de logradouro' },
        { nome: 'estadoEndereco', rotulo: 'Estado' },
        { nome: 'paisEndereco', rotulo: 'País' }
    ];

    function definirCampo(id, valor) {
        document.getElementById(id).value = valor == null ? '' : String(valor);
    }

    function lerCampo(id) {
        return document.getElementById(id).value.trim();
    }

    function lerSelect(nome) {
        return document.querySelector('input[name="' + nome + '"]').value;
    }

    function configuracaoPorNome(opcaoVazia) {
        return {
            valor: function (item) { return item.id; },
            texto: function (item) { return item.nome; },
            opcaoVazia: opcaoVazia
        };
    }

    /** Estados dependem do país escolhido. */
    async function carregarEstadosDoPais(paisId, estadoSelecionado) {
        var estados = paisId ? await CadastroFornecedores.listarEstados(paisId) : [];
        CadastroFornecedores.preencherOpcoesDoSelect('estadoEndereco', estados, configuracaoPorNome('Selecione...'));
        CadastroFornecedores.definirValorDoSelect('estadoEndereco', estadoSelecionado || '');
    }

    async function carregarListas() {
        var listas = await Promise.all([
            CadastroFornecedores.listarTiposTelefone(),
            CadastroFornecedores.listarTiposLogradouro(),
            CadastroFornecedores.listarPaises()
        ]);
        var paises = listas[2];

        CadastroFornecedores.preencherOpcoesDoSelect('tipoTelefone', listas[0], configuracaoPorNome('Selecione...'));
        CadastroFornecedores.preencherOpcoesDoSelect('tipoLogradouro', listas[1], configuracaoPorNome('Selecione...'));
        CadastroFornecedores.preencherOpcoesDoSelect('paisEndereco', paises, configuracaoPorNome('Selecione...'));

        /* Com um único país cadastrado (Brasil), ele já vem escolhido. */
        if (paises.length === 1) {
            CadastroFornecedores.definirValorDoSelect('paisEndereco', paises[0].id);
            await carregarEstadosDoPais(paises[0].id);
        }
    }

    async function preencherFormulario(fornecedor) {
        var telefone = (fornecedor.telefones && fornecedor.telefones[0]) || {};
        var endereco = fornecedor.endereco || {};

        definirCampo('codigo', fornecedor.codigo);
        definirCampo('cnpj', CadastroFornecedores.formatarCnpj(fornecedor.cnpj));
        definirCampo('razao-social', fornecedor.razaoSocial);
        definirCampo('nome-fantasia', fornecedor.nomeFantasia);
        definirCampo('email', fornecedor.email);
        definirCampo('tel-ddd', telefone.ddd);
        definirCampo('tel-numero', telefone.numero);
        definirCampo('end-logradouro', endereco.logradouro);
        definirCampo('end-numero', endereco.numero);
        definirCampo('end-complemento', endereco.complemento);
        definirCampo('end-bairro', endereco.bairro);
        definirCampo('end-cep', endereco.cep);
        definirCampo('end-cidade', endereco.cidade);
        definirCampo('status-fornecedor', fornecedor.status);

        CadastroFornecedores.definirValorDoSelect('tipoTelefone', telefone.tipoTelefoneId);
        CadastroFornecedores.definirValorDoSelect('tipoLogradouro', endereco.tipoLogradouroId);
        CadastroFornecedores.definirValorDoSelect('paisEndereco', endereco.paisId);
        await carregarEstadosDoPais(endereco.paisId, endereco.estadoId);
    }

    /**
     * Monta o FornecedorRequest da API a partir do formulário.
     * Documentos e telefones vão só com números, como o banco armazena.
     * A tela edita um telefone; na alteração, os demais telefones já cadastrados são mantidos.
     */
    function montarCorpo() {
        var digitos = CadastroFornecedores.somenteDigitos;
        var telefones = [{
            tipoTelefoneId: Number(lerSelect('tipoTelefone')),
            ddd: digitos(lerCampo('tel-ddd')),
            numero: digitos(lerCampo('tel-numero'))
        }];

        if (fornecedorCarregado && fornecedorCarregado.telefones) {
            fornecedorCarregado.telefones.slice(1).forEach(function (telefone) {
                telefones.push({
                    tipoTelefoneId: telefone.tipoTelefoneId,
                    ddd: telefone.ddd,
                    numero: telefone.numero
                });
            });
        }

        return {
            razaoSocial: lerCampo('razao-social'),
            nomeFantasia: lerCampo('nome-fantasia'),
            cnpj: digitos(lerCampo('cnpj')),
            email: lerCampo('email'),
            endereco: {
                tipoLogradouroId: Number(lerSelect('tipoLogradouro')),
                logradouro: lerCampo('end-logradouro'),
                numero: lerCampo('end-numero'),
                complemento: lerCampo('end-complemento') || null,
                bairro: lerCampo('end-bairro'),
                cep: digitos(lerCampo('end-cep')),
                cidade: lerCampo('end-cidade'),
                estadoId: Number(lerSelect('estadoEndereco')),
                paisId: Number(lerSelect('paisEndereco'))
            },
            telefones: telefones
        };
    }

    async function aoSalvar(evento) {
        evento.preventDefault();

        /* Inputs ocultos não passam pela validação nativa do navegador; os selects são conferidos aqui. */
        var faltando = SELECTS_OBRIGATORIOS.filter(function (select) {
            return !lerSelect(select.nome);
        }).map(function (select) {
            return select.rotulo;
        });
        if (faltando.length > 0) {
            alert('Selecione: ' + faltando.join(', ') + '.');
            return;
        }

        var botao = document.getElementById('btn-salvar');
        botao.disabled = true;
        try {
            var codigo = fornecedorCarregado ? fornecedorCarregado.codigo : null;
            var salvo = await CadastroFornecedores.salvarFornecedor(montarCorpo(), codigo);
            alert((codigo ? 'Fornecedor alterado' : 'Fornecedor cadastrado') + ' com sucesso! Código: ' + salvo.codigo);
            window.location.href = CadastroFornecedores.urlDeVoltaDaTela(window.location.search);
        } catch (erro) {
            alert(erro.message);
        } finally {
            botao.disabled = false;
        }
    }

    /** A1.1: na visualização nenhum campo pode ser editado, e o status entra na tela. */
    function aplicarSomenteLeitura() {
        document.querySelectorAll('.form-cadastro input, .form-cadastro textarea').forEach(function (campo) {
            campo.readOnly = true;
            campo.removeAttribute('required');
        });

        document.querySelectorAll('.custom-select').forEach(function (select) {
            select.classList.add('somente-leitura');
            select.setAttribute('tabindex', '-1');
        });

        document.getElementById('grupo-status').hidden = false;
        document.getElementById('btn-salvar').hidden = true;
    }

    async function iniciarCadastro() {
        var params = new URLSearchParams(window.location.search);
        var modo = params.get('modo') || 'novo';
        var titulo = document.getElementById('titulo-cadastro');
        var formulario = document.querySelector('.form-cadastro');

        if (modo === 'visualizar') {
            titulo.textContent = 'Visualizar Fornecedor';
            document.title = 'Visualizar Fornecedor';
            aplicarSomenteLeitura();
            formulario.addEventListener('submit', function (evento) {
                evento.preventDefault();
            });
        } else {
            if (modo === 'alterar') {
                titulo.textContent = 'Alterar Fornecedor';
                document.title = 'Alterar Fornecedor';
            }
            formulario.addEventListener('submit', aoSalvar);
        }

        document.getElementById('btn-cancelar').addEventListener('click', function () {
            window.location.href = CadastroFornecedores.urlDeVoltaDaTela(window.location.search);
        });
        document.querySelector('input[name="paisEndereco"]').addEventListener('change', function (evento) {
            carregarEstadosDoPais(evento.target.value).catch(function (erro) {
                alert(erro.message);
            });
        });

        try {
            await carregarListas();

            if (modo === 'visualizar' || modo === 'alterar') {
                var codigo = params.get('codigo');
                if (!codigo) {
                    alert('Nenhum fornecedor informado. Selecione um fornecedor na tela de busca.');
                    window.location.href = 'form-busca.html';
                    return;
                }
                fornecedorCarregado = await CadastroFornecedores.obterFornecedor(codigo);
                await preencherFormulario(fornecedorCarregado);
            } else if (params.get('cnpj')) {
                definirCampo('cnpj', params.get('cnpj'));
            }
        } catch (erro) {
            alert(erro.message);
        }
    }

    document.addEventListener('DOMContentLoaded', function () {
        if (document.body.getAttribute('data-tela') === 'cadastro') {
            iniciarCadastro();
        }
    });
})();

/* ===================== 5. INATIVAÇÃO E ATIVAÇÃO ===================== */
/*
 * Tela 11.4 do CDU01: a mesma tela atende inativação (A4) e ativação (A5).
 * O modo vem do status atual do fornecedor: Ativo → inativar, Inativo → ativar.
 * As categorias são carregadas da API conforme o modo.
 */
(function () {
    var fornecedorAtual = null;
    var modoAtual = 'inativar';

    function voltar() {
        window.location.href = CadastroFornecedores.urlDeVoltaDaTela(window.location.search);
    }

    async function carregarCategorias(modo) {
        var tipo = modo === 'inativar' ? 'Inativacao' : 'Ativacao';
        var categorias = await CadastroFornecedores.listarCategorias(tipo);
        CadastroFornecedores.preencherOpcoesDoSelect('categoria', categorias, {
            valor: function (categoria) { return categoria.id; },
            texto: function (categoria) { return categoria.nome; },
            opcaoVazia: null
        });
    }

    function aplicarModo(modo) {
        var texto = modo === 'inativar' ? 'Inativar Fornecedor' : 'Ativar Fornecedor';
        document.getElementById('titulo-pagina').textContent = texto;
        document.title = texto;
    }

    async function confirmarOperacao(evento) {
        evento.preventDefault();
        var categoria = document.getElementById('categoria-input').value;
        var justificativa = document.getElementById('justificativa').value.trim();

        /* E4: categoria e justificativa são obrigatórias. */
        if (!categoria) {
            alert('Por favor, selecione uma categoria.');
            return;
        }
        if (!justificativa) {
            alert('A justificativa é obrigatória.');
            return;
        }
        if (!fornecedorAtual) {
            alert('Nenhum fornecedor selecionado.');
            return;
        }

        var botao = document.getElementById('btn-confirmar');
        botao.disabled = true;
        try {
            await CadastroFornecedores.movimentarStatus(fornecedorAtual.codigo, modoAtual, Number(categoria), justificativa);
            /* A4.5 / A5.5 */
            alert('Operação registrada com sucesso!');
            voltar();
        } catch (erro) {
            alert(erro.message);
            botao.disabled = false;
        }
    }

    async function iniciarMovimentacao() {
        var resumo = document.getElementById('fornecedor-resumo');
        var botaoConfirmar = document.getElementById('btn-confirmar');
        var codigo = new URLSearchParams(window.location.search).get('codigo');

        document.getElementById('form-operacao').addEventListener('submit', confirmarOperacao);
        document.getElementById('btn-cancelar-operacao').addEventListener('click', voltar);

        if (!codigo) {
            resumo.textContent = 'nenhum selecionado. Escolha um fornecedor na Tela de Busca.';
            botaoConfirmar.disabled = true;
            return;
        }

        try {
            fornecedorAtual = await CadastroFornecedores.obterFornecedor(codigo);
            resumo.textContent = fornecedorAtual.codigo + ' ' + fornecedorAtual.razaoSocial;
            modoAtual = fornecedorAtual.status === 'Ativo' ? 'inativar' : 'ativar';
            aplicarModo(modoAtual);
            await carregarCategorias(modoAtual);
        } catch (erro) {
            alert(erro.message);
            botaoConfirmar.disabled = true;
        }
    }

    document.addEventListener('DOMContentLoaded', function () {
        if (document.body.getAttribute('data-tela') === 'movimentacao') {
            iniciarMovimentacao();
        }
    });
})();
