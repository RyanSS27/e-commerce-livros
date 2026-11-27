using ECommerceAPI.Aplicacao.Dtos;
using ECommerceAPI.Aplicacao.Interfaces;
using ECommerceAPI.Dominio.Entities;
using ECommerceAPI.WebApi.Dtos;
using ECommerceAPI.WebApi.Dtos.Request;
using ECommerceAPI.WebApi.Dtos.Response;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceAPI.WebApi.Controllers;

[ApiController]
[Route("api/fornecedores")]
public sealed class FornecedorController : ControllerBase
{
    private readonly IFachada<Fornecedor> _fachada;

    public FornecedorController(IFachada<Fornecedor> fachada)
    {
        _fachada = fachada;
    }

    [HttpGet]
    public async Task<IActionResult> Consultar(
        [FromQuery] ConsultarFornecedorQuery query,
        [FromHeader(Name = "X-Usuario-Id")] int? usuarioId)
    {
        var resultado = await _fachada.ConsultarAsync(query.ParaFiltro(), usuarioId);
        return ResponderLista(resultado);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Visualizar(
        int id,
        [FromHeader(Name = "X-Usuario-Id")] int? usuarioId)
    {
        var resultado = await _fachada.VisualizarAsync(id, usuarioId);
        return ResponderItem(resultado, StatusCodes.Status200OK);
    }

    [HttpPost]
    public async Task<IActionResult> Salvar(
        [FromBody] FornecedorRequest request,
        [FromHeader(Name = "X-Usuario-Id")] int? usuarioId)
    {
        var resultado = await _fachada.SalvarAsync(request.ParaEntidade(), usuarioId);
        return ResponderItem(resultado, StatusCodes.Status201Created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Alterar(
        int id,
        [FromBody] FornecedorRequest request,
        [FromHeader(Name = "X-Usuario-Id")] int? usuarioId)
    {
        var resultado = await _fachada.AlterarAsync(id, request.ParaEntidade(), usuarioId);
        return ResponderItem(resultado, StatusCodes.Status200OK);
    }

    [HttpPatch("{id:int}/inativar")]
    public async Task<IActionResult> Inativar(
        int id,
        [FromBody] MovimentarStatusRequest request,
        [FromHeader(Name = "X-Usuario-Id")] int? usuarioId)
    {
        var resultado = await _fachada.InativarAsync(id, request.CategoriaId, request.Justificativa, usuarioId);
        return ResponderItem(resultado, StatusCodes.Status200OK);
    }

    [HttpPatch("{id:int}/ativar")]
    public async Task<IActionResult> Ativar(
        int id,
        [FromBody] MovimentarStatusRequest request,
        [FromHeader(Name = "X-Usuario-Id")] int? usuarioId)
    {
        var resultado = await _fachada.AtivarAsync(id, request.CategoriaId, request.Justificativa, usuarioId);
        return ResponderItem(resultado, StatusCodes.Status200OK);
    }

    private IActionResult ResponderItem(Resultado<Fornecedor> resultado, int statusSucesso)
    {
        if (resultado.TemErro())
        {
            return BadRequest(new ApiResponse<FornecedorResponse>
            {
                Sucesso = false,
                Mensagens = resultado.MensagensErro
            });
        }

        var dto = FornecedorResponse.DeEntidade(resultado.Entidades[0]);
        return StatusCode(statusSucesso, new ApiResponse<FornecedorResponse>
        {
            Sucesso = true,
            Dados = dto
        });
    }

    private IActionResult ResponderLista(Resultado<Fornecedor> resultado)
    {
        if (resultado.TemErro())
        {
            return BadRequest(new ApiResponse<List<FornecedorResponse>>
            {
                Sucesso = false,
                Mensagens = resultado.MensagensErro
            });
        }

        var lista = new List<FornecedorResponse>();
        foreach (var f in resultado.Entidades)
        {
            lista.Add(FornecedorResponse.DeEntidade(f));
        }

        return Ok(new ApiResponse<List<FornecedorResponse>>
        {
            Sucesso = true,
            Mensagens = lista.Count == 0 ? ["Nenhum fornecedor encontrado."] : [],
            Dados = lista
        });
    }
}