using ECommerceAPI.Aplicacao.Dtos;
using ECommerceAPI.Aplicacao.Interfaces;
using ECommerceAPI.Dominio.Entities;
using ECommerceAPI.Dominio.Entities.Contatos;
using ECommerceAPI.Dominio.Entities.Enderecos;
using ECommerceAPI.Dominio.Enums;

namespace ECommerceAPI.Aplicacao.Implementacoes.Fachadas;

public sealed class DominioFacade
{
    private readonly IDAO<Categoria> _categoriaDao;
    private readonly IDAO<Estado> _estadoDao;
    private readonly IDAO<Pais> _paisDao;
    private readonly IDAO<TipoLogradouro> _tipoLogradouroDao;
    private readonly IDAO<TipoTelefone> _tipoTelefoneDao;

    public DominioFacade(
        IDAO<Categoria> categoriaDao,
        IDAO<Estado> estadoDao,
        IDAO<Pais> paisDao,
        IDAO<TipoLogradouro> tipoLogradouroDao,
        IDAO<TipoTelefone> tipoTelefoneDao)
    {
        _categoriaDao = categoriaDao;
        _estadoDao = estadoDao;
        _paisDao = paisDao;
        _tipoLogradouroDao = tipoLogradouroDao;
        _tipoTelefoneDao = tipoTelefoneDao;
    }

    public async Task<IReadOnlyList<Categoria>> ListarCategoriasAsync(TipoMovimentacaoStatus? tipo)
    {
        var todas = await _categoriaDao.ConsultarAsync(new FiltroVazio());
        if (!tipo.HasValue)
        {
            return todas;
        }

        var filtradas = new List<Categoria>();
        foreach (var item in todas)
        {
            if (item.Tipo == tipo.Value)
            {
                filtradas.Add(item);
            }
        }
        return filtradas;
    }

    public async Task<IReadOnlyList<Estado>> ListarEstadosAsync(int? paisId)
    {
        var todos = await _estadoDao.ConsultarAsync(new FiltroVazio());
        if (!paisId.HasValue)
        {
            return todos;
        }

        var filtrados = new List<Estado>();
        foreach (var item in todos)
        {
            if (item.PaisId == paisId.Value)
            {
                filtrados.Add(item);
            }
        }
        return filtrados;
    }

    public Task<List<Pais>> ListarPaisesAsync()
    {
        return _paisDao.ConsultarAsync(new FiltroVazio());
    }

    public Task<List<TipoLogradouro>> ListarTiposLogradouroAsync()
    {
        return _tipoLogradouroDao.ConsultarAsync(new FiltroVazio());
    }

    public Task<List<TipoTelefone>> ListarTiposTelefoneAsync()
    {
        return _tipoTelefoneDao.ConsultarAsync(new FiltroVazio());
    }

    private sealed class FiltroVazio : Filtro
    {
    }
}