namespace ECommerceAPI.Dominio.Entities.Enderecos;

public abstract class Endereco
{
    public int TipoLogradouroId { get; protected set; }
    public TipoLogradouro? TipoLogradouro { get; protected set; }
    public string Logradouro { get; protected set; } = string.Empty;
    public string Numero { get; protected set; } = string.Empty;
    public string Bairro { get; protected set; } = string.Empty;
    public string Cep { get; protected set; } = string.Empty;
    public string Cidade { get; protected set; } = string.Empty;
    public int EstadoId { get; protected set; }
    public Estado? Estado { get; protected set; }
    public int PaisId { get; protected set; }
    public Pais? Pais { get; protected set; }
}