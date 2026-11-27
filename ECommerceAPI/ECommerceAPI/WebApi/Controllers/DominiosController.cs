using ECommerceAPI.Aplicacao.Implementacoes.Fachadas;
using ECommerceAPI.Dominio.Enums;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceAPI.WebApi.Controllers;

[ApiController]
[Route("api/dominios")]
public sealed class DominiosController : ControllerBase
{
    private readonly DominioFacade _fachada;

    public DominiosController(DominioFacade fachada)
    {
        _fachada = fachada;
    }

    [HttpGet("categorias")]
    public async Task<IActionResult> ListarCategorias([FromQuery] TipoMovimentacaoStatus? tipo)
    {
        return Ok(await _fachada.ListarCategoriasAsync(tipo));
    }

    [HttpGet("estados")]
    public async Task<IActionResult> ListarEstados([FromQuery] int? paisId)
    {
        return Ok(await _fachada.ListarEstadosAsync(paisId));
    }

    [HttpGet("paises")]
    public async Task<IActionResult> ListarPaises()
    {
        return Ok(await _fachada.ListarPaisesAsync());
    }

    [HttpGet("tipos-logradouro")]
    public async Task<IActionResult> ListarTiposLogradouro()
    {
        return Ok(await _fachada.ListarTiposLogradouroAsync());
    }

    [HttpGet("tipos-telefone")]
    public async Task<IActionResult> ListarTiposTelefone()
    {
        return Ok(await _fachada.ListarTiposTelefoneAsync());
    }
}