namespace GoFPatterns.Models;

public interface IObserver
{
    void Atualizar(string mensagem);
}

public interface ISubject
{
    void AdicionarObservador(IObserver observer);
    void RemoverObservador(IObserver observer);
    void NotificarObservadores(string mensagem);
}

public class ProfetaSubject : ISubject
{
    private readonly List<IObserver> _observadores = new();
    public string Nome { get; set; }

    public ProfetaSubject(string nome)
    {
        Nome = nome;
    }

    public void AdicionarObservador(IObserver observer)
    {
        _observadores.Add(observer);
    }

    public void RemoverObservador(IObserver observer)
    {
        _observadores.Remove(observer);
    }

    public void NotificarObservadores(string mensagem)
    {
        foreach (var observer in _observadores)
        {
            observer.Atualizar(mensagem);
        }
    }

    public string AnunciarMensagem(string mensagem)
    {
        var resultado = $"Profeta {Nome} anunciou: {mensagem}";
        NotificarObservadores(resultado);
        return resultado;
    }
}

public class DiscipuloObserver : IObserver
{
    public string Nome { get; set; }

    public DiscipuloObserver(string nome)
    {
        Nome = nome;
    }

    public void Atualizar(string mensagem)
    {
        // O discípulo reage à mensagem do profeta
        Console.WriteLine($"Discípulo {Nome} recebeu: {mensagem}");
    }
} 