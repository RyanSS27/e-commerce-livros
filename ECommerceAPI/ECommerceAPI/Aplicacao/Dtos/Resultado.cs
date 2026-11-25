namespace ECommerceAPI.Aplicacao.Dtos;

public sealed class Resultado<T>
{
    private readonly List<string> _mensagensErro = [];
    private readonly List<T> _entidades = [];

    public IReadOnlyList<string> MensagensErro => _mensagensErro.AsReadOnly();
    public IReadOnlyList<T> Entidades => _entidades.AsReadOnly();

    public bool TemErro() => _mensagensErro.Count > 0;

    public void AddMensagem(string mensagem)
    {
        if (!string.IsNullOrWhiteSpace(mensagem))
            _mensagensErro.Add(mensagem);
    }

    public void AddEntidade(T entidade)
    {
        if (entidade is not null)
            _entidades.Add(entidade);
    }

    public void AddEntidades(IEnumerable<T> entidades)
    {
        if (entidades is not null)
            _entidades.AddRange(entidades);
    }
}