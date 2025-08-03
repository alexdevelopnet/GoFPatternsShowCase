namespace GoFPatterns.Models;

public interface IEstrategiaOracao
{
    string ExecutarOracao();
}

public class EstrategiaAdoracao : IEstrategiaOracao
{
    public string ExecutarOracao()
    {
        return "Adorando ao Senhor com cânticos e louvores";
    }
}

public class EstrategiaSuplica : IEstrategiaOracao
{
    public string ExecutarOracao()
    {
        return "Fazendo súplicas e petições ao Senhor";
    }
}

public class EstrategiaIntercessao : IEstrategiaOracao
{
    public string ExecutarOracao()
    {
        return "Intercedendo pelos outros em oração";
    }
}

public class EstrategiaAcaoGracas : IEstrategiaOracao
{
    public string ExecutarOracao()
    {
        return "Dando graças ao Senhor por suas bênçãos";
    }
}

public class Oracao
{
    private IEstrategiaOracao _estrategia;

    public IEstrategiaOracao EstrategiaAtual => _estrategia;

    public Oracao()
    {
        _estrategia = new EstrategiaAdoracao(); // Estratégia padrão
    }

    public void DefinirEstrategia(IEstrategiaOracao estrategia)
    {
        _estrategia = estrategia;
    }

    public string Executar()
    {
        return _estrategia.ExecutarOracao();
    }
} 