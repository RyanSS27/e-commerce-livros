using ECommerceAPI.Dominio.Comum;

namespace ECommerceAPI.Aplicacao.Dtos;

public sealed class Resultado<T> where T : EntidadeDominio
{
    private readonly List<string> _mensagensErro = [];
    private readonly List<T> _entidades = [];

    public IReadOnlyList<string> MensagensErro
    {
        get { return _mensagensErro; }
    }

    public IReadOnlyList<T> Entidades
    {
        get { return _entidades; }
    }

    public void AddMensagem(string mensagem)
    {
        if (!string.IsNullOrWhiteSpace(mensagem))
        {
            _mensagensErro.Add(mensagem);
        }
    }

    public bool TemErro()
    {
        return _mensagensErro.Count > 0;
    }

    public void AddEntidade(T entidade)
    {
        _entidades.Add(entidade);
    }

    public void AddEntidades(IEnumerable<T> entidades)
    {
        _entidades.AddRange(entidades);
    }
}