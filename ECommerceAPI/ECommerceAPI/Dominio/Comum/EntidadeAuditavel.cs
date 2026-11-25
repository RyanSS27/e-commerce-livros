namespace ECommerceAPI.Dominio.Comum;

public abstract class EntidadeAuditavel : EntidadeDominio
{
    public DateTime DtCadastro { get; set; }
}