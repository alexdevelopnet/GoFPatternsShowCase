namespace GoFPatterns.Models;

public class FaraoEgito
{
    public string ReceberMensagem(IInterpreteAdapter interprete, string sonho)
    {
        return interprete.InterpretarSonho(sonho);
    }
}

public interface IInterpreteAdapter
{
    string InterpretarSonho(string sonho);
}

public class MensagemDeus
{
    public string Revelar(string sonho)
        => $"Mensagem de Deus para o sonho '{sonho}': haverá sete anos de fartura e sete de fome.";
}

public class InterpreteAdapter : IInterpreteAdapter
{
    private readonly MensagemDeus _mensagemDeus;
    public InterpreteAdapter(MensagemDeus mensagemDeus)
    {
        _mensagemDeus = mensagemDeus;
    }
    public string InterpretarSonho(string sonho)
        => $"José interpreta para Faraó: {_mensagemDeus.Revelar(sonho)}";
}
