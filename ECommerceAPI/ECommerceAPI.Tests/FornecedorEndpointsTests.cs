using System.Net;
using System.Net.Http.Json;
using ECommerceAPI.WebApi.Dtos;
using ECommerceAPI.WebApi.Dtos.FornecedorDtos;
using ECommerceAPI.WebApi.Dtos.Request;
using ECommerceAPI.WebApi.Dtos.Response;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.VisualStudio.TestPlatform.TestHost;

namespace ECommerceAPI.Tests;

public sealed class FornecedorEndpointsTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public FornecedorEndpointsTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Theory]
    [InlineData("/api/dominios/paises")]
    [InlineData("/api/dominios/estados?paisId=1")]
    [InlineData("/api/dominios/tipos-logradouro")]
    [InlineData("/api/dominios/tipos-telefone")]
    [InlineData("/api/dominios/categorias?tipo=Inativacao")]
    [InlineData("/api/dominios/categorias?tipo=Ativacao")]
    public async Task Dominios_DeveRetornarDadosPreCarregados(string url)
    {
        var response = await _client.GetAsync(url);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var conteudo = await response.Content.ReadAsStringAsync();
        Assert.False(string.IsNullOrWhiteSpace(conteudo));
        Assert.NotEqual("[]", conteudo);
    }

    [Fact]
    public async Task Consultar_ComFiltrosCombinados_DeveRetornarFornecedoresCorrespondentes()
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

    [Fact]
    public async Task Visualizar_FornecedorInexistente_DeveRetornarBadRequest()
    {
        var response = await _client.GetAsync("/api/fornecedores/999999");
        var erroDetalhado = await response.Content.ReadAsStringAsync();
        Assert.True(response.StatusCode == HttpStatusCode.BadRequest, erroDetalhado);
    }

    [Fact]
    public async Task Salvar_DadosInvalidos_DeveAcumularMensagensDeValidacao()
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

    [Fact]
    public async Task Salvar_CnpjDuplicado_DeveBloquearCadastro()
    {
        var request = CriarRequestValido("11222333000181"); // CNPJ já inserido na carga inicial

        var response = await _client.PostAsJsonAsync("/api/fornecedores", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<ApiResponse<FornecedorResponse>>();

        Assert.NotNull(body);
        Assert.False(body.Sucesso);
        Assert.Contains(body.Mensagens, m => m.Contains("CNPJ", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task FluxoCompleto_SalvarAlterarInativarEAtivar_DeveFuncionarComAuditoria()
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

        // 6. Reativar fornecedor Inativo corretamente (PATCH /ativar)
        var ativarOk = await _client.PatchAsJsonAsync(
            $"/api/fornecedores/{id}/ativar",
            new MovimentarStatusRequest { CategoriaId = 7, Justificativa = "Reativação aprovada após teste automatizado." });
        Assert.Equal(HttpStatusCode.OK, ativarOk.StatusCode);

        var reativado = await ativarOk.Content.ReadFromJsonAsync<ApiResponse<FornecedorResponse>>();
        Assert.Equal("Ativo", reativado?.Dados?.Status);
        Assert.NotNull(reativado?.Dados?.HistoricosStatus);
        Assert.Equal(2, reativado.Dados.HistoricosStatus.Count);
    }

    [Fact]
    public async Task Permissoes_UsuarioOperador_DevePermitirConsultaEBloquearEscrita()
    {
        using var requisicaoGet = new HttpRequestMessage(HttpMethod.Get, "/api/fornecedores/1");
        requisicaoGet.Headers.Add("X-Usuario-Id", "2");

        var getResponse = await _client.SendAsync(requisicaoGet);
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        using var requisicaoPost = new HttpRequestMessage(HttpMethod.Post, "/api/fornecedores");
        requisicaoPost.Headers.Add("X-Usuario-Id", "2");
        requisicaoPost.Content = JsonContent.Create(CriarRequestValido(GerarCnpjAleatorio()));

        var postResponse = await _client.SendAsync(requisicaoPost);
        Assert.Equal(HttpStatusCode.BadRequest, postResponse.StatusCode);

        var body = await postResponse.Content.ReadFromJsonAsync<ApiResponse<FornecedorResponse>>();
        Assert.NotNull(body);
        Assert.Contains(body.Mensagens, m => m.Contains("permissão", StringComparison.OrdinalIgnoreCase));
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
}