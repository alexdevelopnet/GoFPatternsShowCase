namespace GoFPatterns.Models;

public class ResultadoRitual
{
    public string Mensagem { get; set; } = string.Empty;
    public List<string> Passos { get; set; } = new();
}

public abstract class RitualBase
{
    public ResultadoRitual ExecutarRitual()
    {
        var resultado = new ResultadoRitual();
        
        // Template Method - sequência fixa de passos
        resultado.Passos.Add(Purificar());
        resultado.Passos.Add(PrepararOferta());
        resultado.Passos.Add(Orar());
        resultado.Passos.Add(Abencoar());
        
        resultado.Mensagem = $"Ritual {GetType().Name} executado com {resultado.Passos.Count} passos";
        
        return resultado;
    }

    // Passos fixos (não podem ser alterados pelas subclasses)
    protected virtual string Purificar()
    {
        return "Purificação com água e cinzas";
    }

    protected virtual string Abencoar()
    {
        return "Bênção final do sacerdote";
    }

    // Passos variáveis (devem ser implementados pelas subclasses)
    protected abstract string PrepararOferta();
    protected abstract string Orar();
}

public class RitualOfertaQueimada : RitualBase
{
    protected override string PrepararOferta()
    {
        return "Preparando oferta queimada com animal sem defeito";
    }

    protected override string Orar()
    {
        return "Orando pela expiação dos pecados";
    }
}

public class RitualOfertaPaz : RitualBase
{
    protected override string PrepararOferta()
    {
        return "Preparando oferta de paz com pães e vinho";
    }

    protected override string Orar()
    {
        return "Orando pela paz e comunhão com Deus";
    }
}

public class RitualOfertaPecado : RitualBase
{
    protected override string PrepararOferta()
    {
        return "Preparando oferta pelo pecado com sangue";
    }

    protected override string Orar()
    {
        return "Orando pela confissão e perdão dos pecados";
    }
} 