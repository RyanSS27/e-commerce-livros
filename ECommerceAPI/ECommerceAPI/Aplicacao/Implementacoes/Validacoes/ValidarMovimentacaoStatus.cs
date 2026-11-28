using ECommerceAPI.Aplicacao.Interfaces;
using ECommerceAPI.Dominio.Comum;
using ECommerceAPI.Dominio.Entities;
using ECommerceAPI.Dominio.Enums;

namespace ECommerceAPI.Aplicacao.Implementacoes.Validacoes;

public sealed class ValidarMovimentacaoStatus : IStrategy
{
    public Task<string?> ProcessarAsync(EntidadeDominio entidade)
    {
        if (entidade is not Fornecedor f)
        {
            return Task.FromResult<string?>("Entidade inválida: esperado um Fornecedor.");
        }

        var mov = f.MovimentacaoPendente;
        if (mov is null)
        {
            return Task.FromResult<string?>("Dados da movimentação de status não informados.");
        }
        var erros = new List<string>();

        if (mov.Tipo == TipoMovimentacaoStatus.Inativacao && f.StatusAtual == StatusFornecedor.Inativo)
        {
            erros.Add("O fornecedor já se encontra inativo.");
        }

        if (mov.Tipo == TipoMovimentacaoStatus.Ativacao && f.StatusAtual == StatusFornecedor.Ativo)
        {
            erros.Add("O fornecedor já se encontra ativo.");
        }

        if (mov.Categoria is null)
        {
            erros.Add("Categoria da operação é obrigatória e deve existir no sistema.");
        } 
        else if (mov.Categoria.Tipo != mov.Tipo)
        {
            erros.Add("A categoria informada não corresponde ao tipo de movimentação.");
        }

        if (string.IsNullOrWhiteSpace(mov.Justificativa))
        {
            erros.Add("Justificativa é obrigatória.");
        }
        else if (mov.Justificativa.Length > 255)
        {
            erros.Add("Justificativa deve ter no máximo 255 caracteres.");
        }
        
        return Task.FromResult(erros.Count > 0 ? string.Join(" ", erros) : null);
    }
}