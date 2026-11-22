namespace ECommerceAPI.Dominio.Comum;

public abstract class EntidadeDominio
{
    public int Id { get; protected set; }
    public DateTime DtCadastro { get; set; }
}