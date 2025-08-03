namespace GoFPatterns.Models;

// Implementação (Dom)
public interface IDom
{
    string ExercerDom();
}

public class DomProfecia : IDom
{
    public string ExercerDom() => "Proferindo mensagem profética do Senhor";
}

public class DomEnsino : IDom
{
    public string ExercerDom() => "Ensinando a Palavra com sabedoria";
}

public class DomCura : IDom
{
    public string ExercerDom() => "Orando pela cura dos enfermos";
}

// Abstração (Ministério)
public abstract class Ministerio
{
    protected readonly IDom _dom;

    protected Ministerio(IDom dom)
    {
        _dom = dom;
    }

    public abstract string ExercerMinisterio();
}

public class Apostolo : Ministerio
{
    public Apostolo(IDom dom) : base(dom) { }

    public override string ExercerMinisterio()
    {
        return $"Apóstolo: {_dom.ExercerDom()} e plantando igrejas";
    }
}

public class ProfetaMinisterio : Ministerio
{
    public ProfetaMinisterio(IDom dom) : base(dom) { }

    public override string ExercerMinisterio()
    {
        return $"Profeta: {_dom.ExercerDom()} e revelando a vontade de Deus";
    }
}

public class Evangelista : Ministerio
{
    public Evangelista(IDom dom) : base(dom) { }

    public override string ExercerMinisterio()
    {
        return $"Evangelista: {_dom.ExercerDom()} e pregando o evangelho";
    }
}

public static class MinisterioFactory
{
    public static Ministerio CriarMinistro(string tipoMinisterio, string tipoDom)
    {
        IDom dom = tipoDom.ToLower() switch
        {
            "profecia" => new DomProfecia(),
            "ensino" => new DomEnsino(),
            "cura" => new DomCura(),
            _ => new DomProfecia()
        };

        return tipoMinisterio.ToLower() switch
        {
            "apostolo" => new Apostolo(dom),
            "profeta" => new ProfetaMinisterio(dom),
            "evangelista" => new Evangelista(dom),
            _ => new Apostolo(dom)
        };
    }
} 