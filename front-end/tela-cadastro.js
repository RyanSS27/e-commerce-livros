/*
 * A tela de cadastro já existente também atende inclusão (P4), alteração (A3)
 * e visualização somente leitura (A1), conforme o modo recebido da busca.
 */
(function () {
    function definirCampo(id, valor) {
        var campo = document.getElementById(id);
        var texto = valor || '';
        campo.value = texto;
        campo.setAttribute('value', texto);
    }

    function preencherFormulario(fornecedor) {
        definirCampo('codigo', fornecedor.codigo);
        definirCampo('cnpj', fornecedor.cnpj);
        definirCampo('razao-social', fornecedor.razaoSocial);
        definirCampo('nome-fantasia', fornecedor.nomeFantasia);
        definirCampo('email', fornecedor.email);
        definirCampo('tel-ddd', fornecedor.telefone.ddd);
        definirCampo('tel-numero', fornecedor.telefone.numero);
        definirCampo('end-logradouro', fornecedor.endereco.logradouro);
        definirCampo('end-numero', fornecedor.endereco.numero);
        definirCampo('end-complemento', fornecedor.endereco.complemento);
        definirCampo('end-bairro', fornecedor.endereco.bairro);
        definirCampo('end-cep', fornecedor.endereco.cep);
        definirCampo('end-cidade', fornecedor.endereco.cidade);
        definirCampo('status-fornecedor', fornecedor.status);

        CadastroFornecedores.definirValorDoSelect('tipoTelefone', fornecedor.telefone.tipo);
        CadastroFornecedores.definirValorDoSelect('tipoLogradouro', fornecedor.endereco.tipoLogradouro);
        CadastroFornecedores.definirValorDoSelect('estadoEndereco', fornecedor.endereco.estado);
        CadastroFornecedores.definirValorDoSelect('paisEndereco', fornecedor.endereco.pais);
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

        document.querySelectorAll('.form-cadastro input[type="hidden"]').forEach(function (campo) {
            campo.removeAttribute('required');
        });

        document.getElementById('grupo-status').hidden = false;
        document.getElementById('btn-salvar').hidden = true;
    }

    function iniciarCadastro() {
        var params = new URLSearchParams(window.location.search);
        var modo = params.get('modo') || 'novo';
        var titulo = document.getElementById('titulo-cadastro');
        var formulario = document.querySelector('.form-cadastro');

        if (modo === 'visualizar') {
            titulo.textContent = 'Visualizar Fornecedor';
            document.title = 'Visualizar Fornecedor';
        } else if (modo === 'alterar') {
            titulo.textContent = 'Alterar Fornecedor';
            document.title = 'Alterar Fornecedor';
        }

        if (modo === 'visualizar' || modo === 'alterar') {
            var fornecedor = CadastroFornecedores.obterFornecedorPorCodigo(params.get('codigo'));
            if (fornecedor) {
                preencherFormulario(fornecedor);
            }
        } else if (params.get('cnpj')) {
            definirCampo('cnpj', params.get('cnpj'));
        }

        if (modo === 'visualizar') {
            aplicarSomenteLeitura();
            formulario.addEventListener('submit', function (evento) {
                evento.preventDefault();
            });
        }

        document.getElementById('btn-cancelar').addEventListener('click', function () {
            window.location.href = CadastroFornecedores.urlDeVoltaDaTela(window.location.search);
        });
    }

    document.addEventListener('DOMContentLoaded', iniciarCadastro);
})();
