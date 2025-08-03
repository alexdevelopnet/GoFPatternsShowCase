namespace GoFPatterns.Models;

public abstract class Praga
{
    public string Nome { get; set; } = string.Empty;
    public abstract string AtingirEgito();
}

public class PragaDeGafanhotos : Praga
{
    public PragaDeGafanhotos() { Nome = "Gafanhotos"; }
    public override string AtingirEgito() => $"Praga dos {Nome}: gafanhotos cobrem toda a terra do Egito!";
}

public class PragaDeRas : Praga
{
    public PragaDeRas() { Nome = "Rãs"; }
    public override string AtingirEgito() => $"Praga das {Nome}: rãs invadem casas e campos!";
}

public class PragaDeSangue : Praga
{
    public PragaDeSangue() { Nome = "Sangue"; }
    public override string AtingirEgito() => $"Praga do {Nome}: águas do Nilo se tornam sangue!";
}
