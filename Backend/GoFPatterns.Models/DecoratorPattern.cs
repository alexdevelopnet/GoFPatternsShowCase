namespace GoFPatterns.Models;

public abstract class Sacerdote
{
    public abstract string ExecutarRitual();
}

public class SumoSacerdote : Sacerdote
{
    public override string ExecutarRitual()
    {
        return "Executando ritual básico do sumo sacerdote";
    }
}

public abstract class VestimentaDecorator : Sacerdote
{
    protected readonly Sacerdote _sacerdote;

    protected VestimentaDecorator(Sacerdote sacerdote)
    {
        _sacerdote = sacerdote;
    }

    public override string ExecutarRitual()
    {
        return _sacerdote.ExecutarRitual();
    }
}

public class PeitoralDecorator : VestimentaDecorator
{
    public PeitoralDecorator(Sacerdote sacerdote) : base(sacerdote) { }

    public override string ExecutarRitual()
    {
        return $"{base.ExecutarRitual()} com peitoral de julgamento";
    }
}

public class TurbanDecorator : VestimentaDecorator
{
    public TurbanDecorator(Sacerdote sacerdote) : base(sacerdote) { }

    public override string ExecutarRitual()
    {
        return $"{base.ExecutarRitual()} com turban sagrado";
    }
}

public class CintoDecorator : VestimentaDecorator
{
    public CintoDecorator(Sacerdote sacerdote) : base(sacerdote) { }

    public override string ExecutarRitual()
    {
        return $"{base.ExecutarRitual()} com cinto de linho fino";
    }
} 