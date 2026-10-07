/*
 * Dados locais do CDU01 — Manter Cadastro de Fornecedores.
 * Nesta etapa não há banco. A lista e os domínios ficam no próprio JavaScript,
 * como a atividade permite, para a busca e o resultado funcionarem.
 *
 * Ambiguidades da especificação (registrar com o professor, não tratar como regra fechada):
 * 1. O texto não diz se código, razão social, nome fantasia, cidade e CNPJ
 *    filtram por igualdade ou por parte do texto. Aqui a comparação é "contém",
 *    sem diferenciar maiúsculas de minúsculas. No CNPJ também vale digitar só os números.
 * 2. O fluxo E3 manda a mensagem de "nenhum fornecedor" na tela de pesquisa.
 *    A tabela fica na tela de resultado. Sem registros, a pessoa permanece na busca.
 * 3. O botão Novo não está na tabela de elementos da busca, mas o E3 pede para
 *    habilitá-lo nessa tela. Ele só aparece na busca quando a consulta não acha ninguém.
 */
(function () {
    var ESTADOS = [
        { sigla: 'AC', nome: 'Acre' },
        { sigla: 'AL', nome: 'Alagoas' },
        { sigla: 'AP', nome: 'Amapá' },
        { sigla: 'AM', nome: 'Amazonas' },
        { sigla: 'BA', nome: 'Bahia' },
        { sigla: 'CE', nome: 'Ceará' },
        { sigla: 'DF', nome: 'Distrito Federal' },
        { sigla: 'ES', nome: 'Espírito Santo' },
        { sigla: 'GO', nome: 'Goiás' },
        { sigla: 'MA', nome: 'Maranhão' },
        { sigla: 'MT', nome: 'Mato Grosso' },
        { sigla: 'MS', nome: 'Mato Grosso do Sul' },
        { sigla: 'MG', nome: 'Minas Gerais' },
        { sigla: 'PA', nome: 'Pará' },
        { sigla: 'PB', nome: 'Paraíba' },
        { sigla: 'PR', nome: 'Paraná' },
        { sigla: 'PE', nome: 'Pernambuco' },
        { sigla: 'PI', nome: 'Piauí' },
        { sigla: 'RJ', nome: 'Rio de Janeiro' },
        { sigla: 'RN', nome: 'Rio Grande do Norte' },
        { sigla: 'RS', nome: 'Rio Grande do Sul' },
        { sigla: 'RO', nome: 'Rondônia' },
        { sigla: 'RR', nome: 'Roraima' },
        { sigla: 'SC', nome: 'Santa Catarina' },
        { sigla: 'SP', nome: 'São Paulo' },
        { sigla: 'SE', nome: 'Sergipe' },
        { sigla: 'TO', nome: 'Tocantins' }
    ];

    /* Fornecedores de exemplo para exercitar filtro isolado, filtro combinado e o E3. */
    var FORNECEDORES = [
        {
            codigo: 'F0001',
            razaoSocial: 'Companhia das Letras Distribuidora Ltda',
            nomeFantasia: 'Companhia das Letras',
            cnpj: '12.345.678/0001-90',
            email: 'contato@companhiadasletras.com.br',
            telefone: { tipo: 'Comercial', ddd: '11', numero: '33334444' },
            endereco: {
                tipoLogradouro: 'Rua',
                logradouro: 'Bento Freitas',
                numero: '306',
                complemento: 'Conjunto 31',
                bairro: 'República',
                cep: '01220000',
                cidade: 'São Paulo',
                estado: 'SP',
                pais: 'BR'
            },
            status: 'Ativo'
        },
        {
            codigo: 'F0002',
            razaoSocial: 'Editora Record Ltda',
            nomeFantasia: 'Record',
            cnpj: '98.765.432/0001-10',
            email: 'contato@record.com.br',
            telefone: { tipo: 'Comercial', ddd: '21', numero: '22223333' },
            endereco: {
                tipoLogradouro: 'Avenida',
                logradouro: 'Paulo de Frontin',
                numero: '350',
                complemento: '',
                bairro: 'Rio Comprido',
                cep: '20261000',
                cidade: 'Rio de Janeiro',
                estado: 'RJ',
                pais: 'BR'
            },
            status: 'Ativo'
        },
        {
            codigo: 'F0003',
            razaoSocial: 'Leitura Distribuidora Ltda',
            nomeFantasia: 'Leitura',
            cnpj: '11.222.333/0001-81',
            email: 'contato@leitura.com.br',
            telefone: { tipo: 'Celular', ddd: '31', numero: '988887777' },
            endereco: {
                tipoLogradouro: 'Avenida',
                logradouro: 'Afonso Pena',
                numero: '1500',
                complemento: 'Sala 12',
                bairro: 'Centro',
                cep: '30130005',
                cidade: 'Belo Horizonte',
                estado: 'MG',
                pais: 'BR'
            },
            status: 'Ativo'
        },
        {
            codigo: 'F0004',
            razaoSocial: 'Saraiva S.A.',
            nomeFantasia: 'Saraiva',
            cnpj: '45.678.901/0001-23',
            email: 'contato@saraiva.com.br',
            telefone: { tipo: 'Fixo', ddd: '41', numero: '44445555' },
            endereco: {
                tipoLogradouro: 'Rua',
                logradouro: 'XV de Novembro',
                numero: '100',
                complemento: '',
                bairro: 'Centro',
                cep: '80020310',
                cidade: 'Curitiba',
                estado: 'PR',
                pais: 'BR'
            },
            status: 'Inativo'
        },
        {
            codigo: 'F0005',
            razaoSocial: 'Livraria Cultura S.A.',
            nomeFantasia: 'Cultura',
            cnpj: '33.444.555/0001-66',
            email: 'contato@livrariacultura.com.br',
            telefone: { tipo: 'Comercial', ddd: '11', numero: '37778888' },
            endereco: {
                tipoLogradouro: 'Avenida',
                logradouro: 'Paulista',
                numero: '2073',
                complemento: 'Conjunto 21',
                bairro: 'Bela Vista',
                cep: '01311300',
                cidade: 'São Paulo',
                estado: 'SP',
                pais: 'BR'
            },
            status: 'Inativo'
        },
        {
            codigo: 'F0006',
            razaoSocial: 'Editora Intrínseca Ltda',
            nomeFantasia: 'Intrínseca',
            cnpj: '77.888.999/0001-44',
            email: 'contato@intrinseca.com.br',
            telefone: { tipo: 'Celular', ddd: '21', numero: '999998888' },
            endereco: {
                tipoLogradouro: 'Rua',
                logradouro: 'Marquês de São Vicente',
                numero: '99',
                complemento: 'Bloco B',
                bairro: 'Gávea',
                cep: '22451041',
                cidade: 'Rio de Janeiro',
                estado: 'RJ',
                pais: 'BR'
            },
            status: 'Ativo'
        }
    ];

    var CHAVE_SESSAO = 'cdu01-fornecedores';

    function lerSessao() {
        var peloStorage = lerSessionStorage();
        if (peloStorage) {
            return peloStorage;
        }

        return {
            aplicacao: CHAVE_SESSAO,
            consulta: null
        };
    }

    function lerSessionStorage() {
        try {
            var json = sessionStorage.getItem(CHAVE_SESSAO);
            if (!json) {
                return null;
            }
            var dados = JSON.parse(json);
            if (dados && dados.aplicacao === CHAVE_SESSAO) {
                return dados;
            }
        } catch (erro) {
            return null;
        }
        return null;
    }

    function gravarSessao(sessao) {
        sessao.aplicacao = CHAVE_SESSAO;
        var json = JSON.stringify(sessao);

        try {
            sessionStorage.setItem(CHAVE_SESSAO, json);
        } catch (erro) {
            /* Aberto direto do disco, a consulta segue na URL da próxima tela. */
        }
    }

    function lerConsulta() {
        var sessao = lerSessao();
        return sessao.consulta || null;
    }

    /**
     * Guarda os parâmetros usados no Buscar e os códigos encontrados.
     * Uma consulta nova zera a modificação de parâmetros e a seleção (P1.2 / P1.3).
     */
    function gravarConsulta(parametros, codigos, modificada) {
        var sessao = lerSessao();
        sessao.consulta = {
            realizada: true,
            modificada: Boolean(modificada),
            parametros: parametros,
            codigos: codigos,
            selecionado: null
        };
        gravarSessao(sessao);
    }

    /**
     * P1.3: mudar qualquer parâmetro desabilita Novo até a próxima busca.
     */
    function atualizarConsultaModificada(modificada) {
        var sessao = lerSessao();
        if (!sessao.consulta || !sessao.consulta.realizada) {
            return;
        }
        sessao.consulta.modificada = modificado;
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

    /**
     * A consulta vai na URL para as telas se acharem mesmo quando o navegador
     * não compartilha a sessão entre arquivos abertos direto do disco.
     */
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
        if (consulta.codigos && consulta.codigos.length > 0) {
            return 'resultado-busca.html?' + consultaNaUrl;
        }
        return 'form-busca.html?' + consultaNaUrl;
    }

    /**
     * Volta para a busca ou para o resultado levando os filtros na URL.
     * A origem vem do botão que abriu o cadastro ou a inativação.
     */
    function urlDeVoltaDaTela(search) {
        var params = new URLSearchParams(search || '');
        var dados = lerParametrosDaUrl(search);
        if (!dados) {
            return urlDeRetornoDaConsulta();
        }

        var destino = params.get('origem') === 'busca' ? 'form-busca.html' : 'resultado-busca.html';
        params.delete('modo');
        params.delete('codigo');
        params.delete('origem');
        return destino + '?' + params.toString();
    }

    function textoContem(valor, filtro) {
        var termo = String(filtro || '').trim().toLocaleLowerCase('pt-BR');
        if (!termo) {
            return true;
        }
        var conteudo = String(valor || '').toLocaleLowerCase('pt-BR');
        return conteudo.indexOf(termo) !== -1;
    }

    function cnpjContem(cnpj, filtro) {
        var termo = String(filtro || '').trim().toLocaleLowerCase('pt-BR');
        if (!termo) {
            return true;
        }

        var cnpjTexto = String(cnpj || '').toLocaleLowerCase('pt-BR');
        if (cnpjTexto.indexOf(termo) !== -1) {
            return true;
        }

        var digitosFiltro = termo.replace(/\D/g, '');
        if (!digitosFiltro) {
            return false;
        }

        var digitosCnpj = String(cnpj || '').replace(/\D/g, '');
        return digitosCnpj.indexOf(digitosFiltro) !== -1;
    }

    /**
     * Aplica os parâmetros de P1.1 em conjunto (E lógico).
     * Campo vazio não filtra. Status "Todos" também não restringe.
     * Estado e status, quando informados, comparam o valor exato.
     */
    function filtrarFornecedores(parametros) {
        var criterios = parametros || {};

        return FORNECEDORES.filter(function (fornecedor) {
            if (!textoContem(fornecedor.codigo, criterios.codigo)) {
                return false;
            }
            if (!textoContem(fornecedor.razaoSocial, criterios.razaoSocial)) {
                return false;
            }
            if (!textoContem(fornecedor.nomeFantasia, criterios.nomeFantasia)) {
                return false;
            }
            if (!cnpjContem(fornecedor.cnpj, criterios.cnpj)) {
                return false;
            }
            if (!textoContem(fornecedor.endereco.cidade, criterios.cidade)) {
                return false;
            }
            if (criterios.estado && fornecedor.endereco.estado !== criterios.estado) {
                return false;
            }
            if (criterios.status && criterios.status !== 'Todos' && fornecedor.status !== criterios.status) {
                return false;
            }
            return true;
        });
    }

    function obterFornecedorPorCodigo(codigo) {
        var termo = String(codigo || '').trim().toLocaleLowerCase('pt-BR');
        var encontrado = null;

        FORNECEDORES.forEach(function (fornecedor) {
            if (fornecedor.codigo.toLocaleLowerCase('pt-BR') === termo) {
                encontrado = fornecedor;
            }
        });

        return encontrado;
    }

    function listarFornecedoresPorCodigos(codigos) {
        var lista = [];
        (codigos || []).forEach(function (codigo) {
            var fornecedor = obterFornecedorPorCodigo(codigo);
            if (fornecedor) {
                lista.push(fornecedor);
            }
        });
        return lista;
    }

    function nomeDoEstado(sigla) {
        var nome = sigla || '';
        ESTADOS.forEach(function (estado) {
            if (estado.sigla === sigla) {
                nome = estado.nome;
            }
        });
        return nome;
    }

    /**
     * Atualiza o select customizado do projeto (texto visível + input oculto).
     */
    function definirValorDoSelect(nome, valor) {
        if (typeof document === 'undefined') {
            return;
        }

        var input = document.querySelector('input[name="' + nome + '"]');
        if (!input) {
            return;
        }

        var select = input.closest('.custom-select');
        var exibicao = select.querySelector('.select-value');
        var texto = 'Selecione...';
        var valorNormalizado = valor || '';

        select.querySelectorAll('.option').forEach(function (opcao) {
            var valorOpcao = opcao.getAttribute('data-value') || '';
            var selecionada = valorOpcao === valorNormalizado;
            opcao.classList.toggle('selected', selecionada);
            if (selecionada) {
                texto = opcao.textContent.replace(/\s+/g, ' ').trim();
            }
        });

        if (!valorNormalizado) {
            texto = 'Selecione...';
        }

        exibicao.textContent = texto;
        input.value = valorNormalizado;
    }

    var api = {
        ESTADOS: ESTADOS,
        filtrarFornecedores: filtrarFornecedores,
        obterFornecedorPorCodigo: obterFornecedorPorCodigo,
        listarFornecedoresPorCodigos: listarFornecedoresPorCodigos,
        nomeDoEstado: nomeDoEstado,
        lerConsulta: lerConsulta,
        gravarConsulta: gravarConsulta,
        serializarParametros: serializarParametros,
        lerParametrosDaUrl: lerParametrosDaUrl,
        atualizarConsultaModificada: atualizarConsultaModificada,
        salvarFornecedorSelecionado: salvarFornecedorSelecionado,
        urlDeRetornoDaConsulta: urlDeRetornoDaConsulta,
        urlDeVoltaDaTela: urlDeVoltaDaTela,
        definirValorDoSelect: definirValorDoSelect
    };

    if (typeof window !== 'undefined') {
        window.CadastroFornecedores = api;
        try {
            window.name = '';
        } catch (erro) {
            /* O nome da janela não guarda a consulta. */
        }
    }

    if (typeof module !== 'undefined' && module.exports) {
        module.exports = api;
    }
})();
