using System.Net;
using System.Net.Http.Json;
using ECommerceAPI.Infraestrutura.Persistencia.Context;
using ECommerceAPI.WebApi.Dtos;
using ECommerceAPI.WebApi.Dtos.FornecedorDtos;
using ECommerceAPI.WebApi.Dtos.Request;
using ECommerceAPI.WebApi.Dtos.Response;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace ECommerceAPI.Tests;

public sealed class FornecedorEndpointsTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public FornecedorEndpointsTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    // 01. Carga inicial dos domínios pré-carregados (RNF0013)
    [Theory]
    [InlineData("/api/dominios/paises")]
    [InlineData("/api/dominios/estados?paisId=1")]
    [InlineData("/api/dominios/tipos-logradouro")]
    [InlineData("/api/dominios/tipos-telefone")]
    [InlineData("/api/dominios/categorias?tipo=Inativacao")]
    [InlineData("/api/dominios/categorias?tipo=Ativacao")]
    public async Task Teste01_Dominios_DeveRetornarDadosPreCarregados(string url)
    {
        var response = await _client.GetAsync(url);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var conteudo = await response.Content.ReadAsStringAsync();
        Assert.False(string.IsNullOrWhiteSpace(conteudo));
        Assert.NotEqual("[]", conteudo);
    }

    // 02. Consulta com filtros combinados (RF0085)
    [Fact]
    public async Task Teste02_Consultar_ComFiltrosCombinados_DeveRetornarFornecedoresCorrespondentes()
    {
        var response = await _client.GetAsync("/api/fornecedores?estadoId=25&status=Ativo");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<ApiResponse<List<FornecedorResponse>>>();

        Assert.NotNull(body);
        Assert.True(body.Sucesso);
        Assert.NotNull(body.Dados);
        Assert.True(body.Dados.Count >= 2);
        Assert.All(body.Dados, f => Assert.Equal("Ativo", f.Status));
    }

    // 03. Consulta textual parcial (LIKE) e retorno vazio sem erro
    [Fact]
    public async Task Teste03_Consultar_PorTextoParcialESemResultados_DeveRetornarListaFiltradaOuVazia()
    {
        var responseParcial = await _client.GetAsync("/api/fornecedores?razaoSocial=a");
        Assert.Equal(HttpStatusCode.OK, responseParcial.StatusCode);

        var bodyParcial = await responseParcial.Content.ReadFromJsonAsync<ApiResponse<List<FornecedorResponse>>>();
        Assert.NotNull(bodyParcial);
        Assert.True(bodyParcial.Sucesso);
        Assert.NotNull(bodyParcial.Dados);
        Assert.NotEmpty(bodyParcial.Dados);

        var responseVazia = await _client.GetAsync("/api/fornecedores?razaoSocial=FORNECEDOR_INEXISTENTE_XYZ_999");
        Assert.Equal(HttpStatusCode.OK, responseVazia.StatusCode);

        var bodyVazia = await responseVazia.Content.ReadFromJsonAsync<ApiResponse<List<FornecedorResponse>>>();
        Assert.NotNull(bodyVazia);
        Assert.True(bodyVazia.Sucesso);
        Assert.NotNull(bodyVazia.Dados);
        Assert.Empty(bodyVazia.Dados);
    }

    // 04. Visualização pontual de fornecedor inexistente
    [Fact]
    public async Task Teste04_Visualizar_FornecedorInexistente_DeveRetornarBadRequest()
    {
        var response = await _client.GetAsync("/api/fornecedores/999999");
        var erroDetalhado = await response.Content.ReadAsStringAsync();

        Assert.True(response.StatusCode == HttpStatusCode.BadRequest, erroDetalhado);
    }

    // 05. Acúmulo de mensagens de validação nas Strategies
    [Fact]
    public async Task Teste05_Salvar_DadosInvalidos_DeveAcumularMensagensDeValidacao()
    {
        var requestInvalido = new FornecedorRequest
        {
            RazaoSocial = "",
            NomeFantasia = "",
            Cnpj = "123",
            Email = "email-invalido",
            Endereco = new EnderecoDto
            {
                TipoLogradouroId = 1,
                Logradouro = "Rua Teste",
                Numero = "10",
                Bairro = "Centro",
                Cep = "123",
                Cidade = "Mogi das Cruzes",
                EstadoId = 25,
                PaisId = 1
            },
            Telefones = []
        };

        var response = await _client.PostAsJsonAsync("/api/fornecedores", requestInvalido);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<ApiResponse<FornecedorResponse>>();

        Assert.NotNull(body);
        Assert.False(body.Sucesso);
        Assert.True(body.Mensagens.Count >= 4);
    }

    // 06. Higienização de máscaras (CNPJ, CEP, DDD e Telefone armazenados apenas como dígitos)
    [Fact]
    public async Task Teste06_Salvar_ComMascaras_DeveHigienizarParaSomenteDigitos()
    {
        var cnpjLimpo = GerarCnpjAleatorio();
        var request = CriarRequestValido(FormatarCnpj(cnpjLimpo));
        request.Endereco!.Cep = "08710-500";
        request.Telefones[0].Ddd = "(11)";
        request.Telefones[0].Numero = "99999-8888";

        var response = await _client.PostAsJsonAsync("/api/fornecedores", request);
        var corpo = await response.Content.ReadAsStringAsync();
        Assert.True(response.StatusCode == HttpStatusCode.Created, corpo);

        var body = await response.Content.ReadFromJsonAsync<ApiResponse<FornecedorResponse>>();
        Assert.NotNull(body?.Dados);
        Assert.Equal(cnpjLimpo, body.Dados.Cnpj);
        Assert.Equal("08710500", body.Dados.Endereco?.Cep);
        Assert.Equal("11", body.Dados.Telefones[0].Ddd);
        Assert.Equal("999998888", body.Dados.Telefones[0].Numero);
    }

    // 07. Validação de chaves estrangeiras e coerência entre Estado e País
    [Fact]
    public async Task Teste07_Salvar_ChavesEstrangeirasInvalidasOuEstadoIncompativel_DeveBloquear()
    {
        // 1. Estado de São Paulo (25) vinculado a país diferente do Brasil (2)
        var requestPaisIncompativel = CriarRequestValido(GerarCnpjAleatorio());
        requestPaisIncompativel.Endereco!.EstadoId = 25;
        requestPaisIncompativel.Endereco.PaisId = 2;

        var respPais = await _client.PostAsJsonAsync("/api/fornecedores", requestPaisIncompativel);
        Assert.Equal(HttpStatusCode.BadRequest, respPais.StatusCode);

        var bodyPais = await respPais.Content.ReadFromJsonAsync<ApiResponse<FornecedorResponse>>();
        Assert.NotNull(bodyPais);
        Assert.Contains(bodyPais.Mensagens, m => m.Contains("país", StringComparison.OrdinalIgnoreCase));

        // 2. Tipo de logradouro e tipo de telefone inexistentes no banco
        var requestIdsInexistentes = CriarRequestValido(GerarCnpjAleatorio());
        requestIdsInexistentes.Endereco!.TipoLogradouroId = 999;
        requestIdsInexistentes.Telefones[0].TipoTelefoneId = 999;

        var respIds = await _client.PostAsJsonAsync("/api/fornecedores", requestIdsInexistentes);
        Assert.Equal(HttpStatusCode.BadRequest, respIds.StatusCode);

        var bodyIds = await respIds.Content.ReadFromJsonAsync<ApiResponse<FornecedorResponse>>();
        Assert.NotNull(bodyIds);
        Assert.True(bodyIds.Mensagens.Count >= 2);
    }

    // 08. Unicidade de CNPJ (RN0083)
    [Fact]
    public async Task Teste08_Salvar_CnpjDuplicado_DeveBloquearCadastro()
    {
        var request = CriarRequestValido("11222333000181"); // CNPJ já inserido na carga inicial

        var response = await _client.PostAsJsonAsync("/api/fornecedores", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<ApiResponse<FornecedorResponse>>();

        Assert.NotNull(body);
        Assert.False(body.Sucesso);
        Assert.Contains(body.Mensagens, m => m.Contains("CNPJ", StringComparison.OrdinalIgnoreCase));
    }

    // 09. Ciclo de vida completo: Salvar, Alterar, Inativar, Reativar, Histórico e Auditoria (RNF0012)
    [Fact]
    public async Task Teste09_FluxoCompleto_SalvarAlterarInativarEAtivar_DeveFuncionarComAuditoria()
    {
        // 1. Inclusão (POST)
        var cnpjUnico = GerarCnpjAleatorio();
        var requestCriacao = CriarRequestValido(cnpjUnico);

        var postResponse = await _client.PostAsJsonAsync("/api/fornecedores", requestCriacao);
        var corpoPost = await postResponse.Content.ReadAsStringAsync();
        Assert.True(postResponse.StatusCode == HttpStatusCode.Created, corpoPost);

        var criado = await postResponse.Content.ReadFromJsonAsync<ApiResponse<FornecedorResponse>>();
        Assert.NotNull(criado?.Dados);
        int id = criado.Dados.Codigo;
        Assert.Equal("Ativo", criado.Dados.Status);

        // 2. Alteração mantendo o próprio CNPJ (PUT)
        requestCriacao.NomeFantasia = "Nome Fantasia Atualizado Ltda";
        var putResponse = await _client.PutAsJsonAsync($"/api/fornecedores/{id}", requestCriacao);
        Assert.Equal(HttpStatusCode.OK, putResponse.StatusCode);

        var alterado = await putResponse.Content.ReadFromJsonAsync<ApiResponse<FornecedorResponse>>();
        Assert.Equal("Nome Fantasia Atualizado Ltda", alterado?.Dados?.NomeFantasia);

        // 3. Tentar ativar fornecedor que já está Ativo (deve falhar)
        var ativarJaAtivo = await _client.PatchAsJsonAsync(
            $"/api/fornecedores/{id}/ativar",
            new MovimentarStatusRequest { CategoriaId = 5, Justificativa = "Tentativa inválida de ativação." });
        Assert.Equal(HttpStatusCode.BadRequest, ativarJaAtivo.StatusCode);

        // 4. Inativar fornecedor Ativo com categoria incompatível (deve falhar)
        var inativarCategoriaErrada = await _client.PatchAsJsonAsync(
            $"/api/fornecedores/{id}/inativar",
            new MovimentarStatusRequest { CategoriaId = 5, Justificativa = "Categoria de ativação usada na inativação." });
        Assert.Equal(HttpStatusCode.BadRequest, inativarCategoriaErrada.StatusCode);

        // 5. Inativar fornecedor Ativo corretamente (PATCH /inativar)
        var inativarOk = await _client.PatchAsJsonAsync(
            $"/api/fornecedores/{id}/inativar",
            new MovimentarStatusRequest { CategoriaId = 4, Justificativa = "Suspensão temporária para teste automatizado." });
        Assert.Equal(HttpStatusCode.OK, inativarOk.StatusCode);

        var inativado = await inativarOk.Content.ReadFromJsonAsync<ApiResponse<FornecedorResponse>>();
        Assert.Equal("Inativo", inativado?.Dados?.Status);

        // 6. Tentar inativar fornecedor que já está Inativo (deve falhar)
        var inativarJaInativo = await _client.PatchAsJsonAsync(
            $"/api/fornecedores/{id}/inativar",
            new MovimentarStatusRequest { CategoriaId = 4, Justificativa = "Tentativa inválida de inativação dupla." });
        Assert.Equal(HttpStatusCode.BadRequest, inativarJaInativo.StatusCode);

        // 7. Tentar ativar fornecedor Inativo com categoria de inativação (deve falhar)
        var ativarCategoriaErrada = await _client.PatchAsJsonAsync(
            $"/api/fornecedores/{id}/ativar",
            new MovimentarStatusRequest { CategoriaId = 4, Justificativa = "Categoria de inativação usada na ativação." });
        Assert.Equal(HttpStatusCode.BadRequest, ativarCategoriaErrada.StatusCode);

        // 8. Reativar fornecedor Inativo corretamente (PATCH /ativar)
        var ativarOk = await _client.PatchAsJsonAsync(
            $"/api/fornecedores/{id}/ativar",
            new MovimentarStatusRequest { CategoriaId = 7, Justificativa = "Reativação aprovada após teste automatizado." });
        Assert.Equal(HttpStatusCode.OK, ativarOk.StatusCode);

        var reativado = await ativarOk.Content.ReadFromJsonAsync<ApiResponse<FornecedorResponse>>();
        Assert.Equal("Ativo", reativado?.Dados?.Status);
        Assert.NotNull(reativado?.Dados?.HistoricosStatus);
        Assert.Equal(2, reativado.Dados.HistoricosStatus.Count);

        // 9. Verificar os 4 snapshots gravados na tabela de auditoria (Inclusão, Alteração, Inativação e Ativação)
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var totalAuditorias = db.Auditorias.Count(a => a.NomeTabela == "fornecedores" && a.RegistroId == id);
        Assert.Equal(4, totalAuditorias);
    }

    // 10. Controle de permissões: Operador (Id = 2) pode consultar, mas não pode alterar dados
    [Fact]
    public async Task Teste10_Permissoes_UsuarioOperador_DevePermitirConsultaEBloquearEscrita()
    {
        // 1. Consulta permitida
        using var requisicaoGet = new HttpRequestMessage(HttpMethod.Get, "/api/fornecedores/1");
        requisicaoGet.Headers.Add("X-Usuario-Id", "2");

        var getResponse = await _client.SendAsync(requisicaoGet);
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        // 2. Inclusão bloqueada
        using var requisicaoPost = new HttpRequestMessage(HttpMethod.Post, "/api/fornecedores");
        requisicaoPost.Headers.Add("X-Usuario-Id", "2");
        requisicaoPost.Content = JsonContent.Create(CriarRequestValido(GerarCnpjAleatorio()));

        var postResponse = await _client.SendAsync(requisicaoPost);
        Assert.Equal(HttpStatusCode.BadRequest, postResponse.StatusCode);
        var bodyPost = await postResponse.Content.ReadFromJsonAsync<ApiResponse<FornecedorResponse>>();
        Assert.Contains(bodyPost!.Mensagens, m => m.Contains("permissão", StringComparison.OrdinalIgnoreCase));

        // 3. Alteração bloqueada
        using var requisicaoPut = new HttpRequestMessage(HttpMethod.Put, "/api/fornecedores/1");
        requisicaoPut.Headers.Add("X-Usuario-Id", "2");
        requisicaoPut.Content = JsonContent.Create(CriarRequestValido(GerarCnpjAleatorio()));

        var putResponse = await _client.SendAsync(requisicaoPut);
        Assert.Equal(HttpStatusCode.BadRequest, putResponse.StatusCode);
        var bodyPut = await putResponse.Content.ReadFromJsonAsync<ApiResponse<FornecedorResponse>>();
        Assert.Contains(bodyPut!.Mensagens, m => m.Contains("permissão", StringComparison.OrdinalIgnoreCase));

        // 4. Inativação bloqueada
        using var requisicaoInativar = new HttpRequestMessage(HttpMethod.Patch, "/api/fornecedores/1/inativar");
        requisicaoInativar.Headers.Add("X-Usuario-Id", "2");
        requisicaoInativar.Content = JsonContent.Create(new MovimentarStatusRequest { CategoriaId = 4, Justificativa = "Teste permissão." });

        var inativarResponse = await _client.SendAsync(requisicaoInativar);
        Assert.Equal(HttpStatusCode.BadRequest, inativarResponse.StatusCode);
        var bodyInativar = await inativarResponse.Content.ReadFromJsonAsync<ApiResponse<FornecedorResponse>>();
        Assert.Contains(bodyInativar!.Mensagens, m => m.Contains("permissão", StringComparison.OrdinalIgnoreCase));

        // 5. Ativação bloqueada
        using var requisicaoAtivar = new HttpRequestMessage(HttpMethod.Patch, "/api/fornecedores/1/ativar");
        requisicaoAtivar.Headers.Add("X-Usuario-Id", "2");
        requisicaoAtivar.Content = JsonContent.Create(new MovimentarStatusRequest { CategoriaId = 7, Justificativa = "Teste permissão." });

        var ativarResponse = await _client.SendAsync(requisicaoAtivar);
        Assert.Equal(HttpStatusCode.BadRequest, ativarResponse.StatusCode);
        var bodyAtivar = await ativarResponse.Content.ReadFromJsonAsync<ApiResponse<FornecedorResponse>>();
        Assert.Contains(bodyAtivar!.Mensagens, m => m.Contains("permissão", StringComparison.OrdinalIgnoreCase));
    }

    // 11. Controle de acesso: Usuário responsável inexistente deve bloquear operação
    [Fact]
    public async Task Teste11_Permissoes_UsuarioInexistente_DeveBloquearOperacao()
    {
        using var requisicao = new HttpRequestMessage(HttpMethod.Get, "/api/fornecedores");
        requisicao.Headers.Add("X-Usuario-Id", "9999");

        var response = await _client.SendAsync(requisicao);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<ApiResponse<List<FornecedorResponse>>>();
        Assert.NotNull(body);
        Assert.Contains(body.Mensagens, m => m.Contains("Usuário responsável não encontrado", StringComparison.OrdinalIgnoreCase));
    }

    private static FornecedorRequest CriarRequestValido(string cnpj)
    {
        return new FornecedorRequest
        {
            RazaoSocial = "Editora Teste Automatizado Ltda",
            NomeFantasia = "Teste Livros",
            Cnpj = cnpj,
            Email = "teste@editorateste.com.br",
            Endereco = new EnderecoDto
            {
                TipoLogradouroId = 1,
                Logradouro = "Rua das Flores",
                Numero = "123",
                Complemento = "Sala 2",
                Bairro = "Centro",
                Cep = "08710500",
                Cidade = "Mogi das Cruzes",
                EstadoId = 25,
                PaisId = 1
            },
            Telefones =
            [
                new TelefoneDto
                {
                    TipoTelefoneId = 1,
                    Ddd = "11",
                    Numero = "47990011"
                }
            ]
        };
    }

    private static string GerarCnpjAleatorio()
    {
        return Random.Shared.NextInt64(10000000000000, 99999999999999).ToString();
    }

    private static string FormatarCnpj(string cnpj)
    {
        return $"{cnpj[..2]}.{cnpj[2..5]}.{cnpj[5..8]}/{cnpj[8..12]}-{cnpj[12..14]}";
    }
}