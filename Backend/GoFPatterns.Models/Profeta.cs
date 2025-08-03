namespace GoFPatterns.Models;

public abstract class Profeta
{
    public string Nome { get; set; } = string.Empty;
    public abstract string AnunciarMissao();
}

public class Moises : Profeta
{
    public Moises() { Nome = "Moisés"; }
    public override string AnunciarMissao() => $"{Nome}: Libertar o povo do Egito.";
}

public class Samuel : Profeta
{
    public Samuel() { Nome = "Samuel"; }
    public override string AnunciarMissao() => $"{Nome}: Ungir reis e julgar Israel.";
}

public class Jeremias : Profeta
{
    public Jeremias() { Nome = "Jeremias"; }
    public override string AnunciarMissao() => $"{Nome}: Anunciar o juízo e a esperança ao povo.";
}
