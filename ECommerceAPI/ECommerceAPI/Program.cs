using System.Text.Json.Serialization;
using ECommerceAPI.Aplicacao.Implementacoes.Fachadas;
using ECommerceAPI.Aplicacao.Implementacoes.Validacoes;
using ECommerceAPI.Aplicacao.Interfaces;
using ECommerceAPI.Dominio.Entities;
using ECommerceAPI.Dominio.Entities.Contatos;
using ECommerceAPI.Dominio.Entities.Enderecos;
using ECommerceAPI.Infraestrutura.Persistencia.Context;
using ECommerceAPI.Infraestrutura.Persistencia.Daos;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
                       ?? throw new InvalidOperationException("Connection string 'DefaultConnection' não configurada.");

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
});

// DAOs
builder.Services.AddScoped<IDAO<Fornecedor>, FornecedorDao>();
builder.Services.AddScoped<IDAO<RegistroAlteracoesAuditoria>, AuditoriaDao>();
builder.Services.AddScoped<IDAO<Usuario>, DominioDao<Usuario>>();
builder.Services.AddScoped<IDAO<Categoria>, DominioDao<Categoria>>();
builder.Services.AddScoped<IDAO<Estado>, DominioDao<Estado>>();
builder.Services.AddScoped<IDAO<Pais>, DominioDao<Pais>>();
builder.Services.AddScoped<IDAO<TipoLogradouro>, DominioDao<TipoLogradouro>>();
builder.Services.AddScoped<IDAO<TipoTelefone>, DominioDao<TipoTelefone>>();

// Strategies
builder.Services.AddScoped<ValidarDadosObrigatoriosFornecedor>();
builder.Services.AddScoped<ValidarCnpj>();
builder.Services.AddScoped<ValidarEmail>();
builder.Services.AddScoped<ValidarTelefones>();
builder.Services.AddScoped<ValidarEndereco>();
builder.Services.AddScoped<ValidarEnderecoFornecedor>();
builder.Services.AddScoped<ValidarCnpjUnico>();
builder.Services.AddScoped<ValidarMovimentacaoStatus>();
builder.Services.AddScoped<DefinirStatusAtivo>();
builder.Services.AddScoped<ComplementarDataCadastro>();

// Fachadas
builder.Services.AddScoped<IFachada<Fornecedor>, FornecedorFacade>();
builder.Services.AddScoped<DominioFacade>();

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.AddOpenApi();

// Libera o front-end aberto por outro servidor (ex.: Live Server na porta 5500) a chamar a API.
builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontEnd", policy => policy
        .AllowAnyOrigin()
        .AllowAnyHeader()
        .AllowAnyMethod());
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}
else
{
    // Em desenvolvimento o front chama http://localhost:5280; o redirecionamento para HTTPS quebraria o CORS.
    app.UseHttpsRedirection();
}

// Serve a pasta front-end do repositório em http://localhost:5280 (tela inicial: busca de fornecedores).
var pastaFrontEnd = Path.GetFullPath(Path.Combine(builder.Environment.ContentRootPath, "..", "..", "front-end"));
if (Directory.Exists(pastaFrontEnd))
{
    var arquivosFrontEnd = new PhysicalFileProvider(pastaFrontEnd);
    var paginaInicial = new DefaultFilesOptions { FileProvider = arquivosFrontEnd };
    paginaInicial.DefaultFileNames.Clear();
    paginaInicial.DefaultFileNames.Add("form-busca.html");

    app.UseDefaultFiles(paginaInicial);
    app.UseStaticFiles(new StaticFileOptions { FileProvider = arquivosFrontEnd });
}

app.UseCors("FrontEnd");
app.MapControllers();

app.Run();

public partial class Program {}