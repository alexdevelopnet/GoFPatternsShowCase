namespace GoFPatterns.Models;

public class Discipulo
{
    public string Nome { get; set; }
    public Discipulo(string nome) => Nome = nome;
    public string CumprirMissao() => $"{Nome} está cumprindo a missão: pregando, curando e batizando!";
}

public interface ICommand
{
    string Executar();
}

public class EnviarEmMissaoCommand : ICommand
{
    private readonly Discipulo _discipulo;
    public EnviarEmMissaoCommand(Discipulo discipulo)
    {
        _discipulo = discipulo;
    }
    public string Executar() => $"Comando: Enviar {_discipulo.Nome} em missão. {_discipulo.CumprirMissao()}";
}
