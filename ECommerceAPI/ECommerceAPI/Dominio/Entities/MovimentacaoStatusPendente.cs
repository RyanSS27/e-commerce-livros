using ECommerceAPI.Dominio.Enums;

namespace ECommerceAPI.Dominio.Entities;

public sealed record MovimentacaoStatusPendente(
    TipoMovimentacaoStatus Tipo,
    Categoria? Categoria,
    string Justificativa);