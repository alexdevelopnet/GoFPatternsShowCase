namespace GoFPatterns.Models;

public class Pao : ICloneable
{
    public string Nome { get; set; }
    public bool Multiplicado { get; set; }
    public string Descricao => $"{Nome} {(Multiplicado ? "(Multiplicado)" : "(Original)")}";

    public Pao(string nome)
    {
        Nome = nome;
        Multiplicado = false;
    }

    public object Clone()
    {
        var clone = new Pao(Nome)
        {
            Multiplicado = true
        };
        return clone;
    }

    public void Multiplicar()
    {
        Multiplicado = true;
    }
} 