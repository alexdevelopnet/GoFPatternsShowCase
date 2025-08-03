namespace GoFPatterns.Models;

public abstract class MembroIgreja
{
    public string Nome { get; set; } = string.Empty;
    
    public abstract string ExecutarMinisterio();
    public abstract List<string> ListarEstrutura();
}

public class Membro : MembroIgreja
{
    public Membro(string nome)
    {
        Nome = nome;
    }

    public override string ExecutarMinisterio()
    {
        return $"Membro {Nome} servindo com seus dons";
    }

    public override List<string> ListarEstrutura()
    {
        return new List<string> { $"Membro: {Nome}" };
    }
}

public class MinisterioIgreja : MembroIgreja
{
    private readonly List<MembroIgreja> _membros = new();

    public MinisterioIgreja(string nome)
    {
        Nome = nome;
    }

    public void Adicionar(MembroIgreja membro)
    {
        _membros.Add(membro);
    }

    public override string ExecutarMinisterio()
    {
        var resultados = _membros.Select(m => m.ExecutarMinisterio()).ToList();
        return $"Ministério {Nome} coordenando: {string.Join(", ", resultados)}";
    }

    public override List<string> ListarEstrutura()
    {
        var estrutura = new List<string> { $"Ministério: {Nome}" };
        foreach (var membro in _membros)
        {
            estrutura.AddRange(membro.ListarEstrutura().Select(e => $"  {e}"));
        }
        return estrutura;
    }
}

public class Igreja : MembroIgreja
{
    private readonly List<MembroIgreja> _membros = new();

    public Igreja(string nome)
    {
        Nome = nome;
    }

    public void Adicionar(MembroIgreja membro)
    {
        _membros.Add(membro);
    }

    public override string ExecutarMinisterio()
    {
        var resultados = _membros.Select(m => m.ExecutarMinisterio()).ToList();
        return $"Igreja {Nome} funcionando como corpo de Cristo: {string.Join("; ", resultados)}";
    }

    public override List<string> ListarEstrutura()
    {
        var estrutura = new List<string> { $"Igreja: {Nome}" };
        foreach (var membro in _membros)
        {
            estrutura.AddRange(membro.ListarEstrutura().Select(e => $"  {e}"));
        }
        return estrutura;
    }
} 