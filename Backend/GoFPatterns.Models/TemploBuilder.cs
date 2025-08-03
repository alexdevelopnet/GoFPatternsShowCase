namespace GoFPatterns.Models;

public class Templo
{
    public string Descricao { get; set; } = string.Empty;
    public List<string> EtapasConstrucao { get; set; } = new();
    public bool TemFundacao { get; set; }
    public bool TemParedes { get; set; }
    public bool TemTeto { get; set; }
    public bool TemMobiliario { get; set; }
}

public class TemploBuilder
{
    private readonly Templo _templo = new();

    public TemploBuilder ConstruirFundacao()
    {
        _templo.TemFundacao = true;
        _templo.EtapasConstrucao.Add("Fundação construída com pedras de mármore");
        return this;
    }

    public TemploBuilder AdicionarParedes()
    {
        if (!_templo.TemFundacao)
        {
            throw new InvalidOperationException("Não é possível construir paredes sem fundação");
        }
        
        _templo.TemParedes = true;
        _templo.EtapasConstrucao.Add("Paredes construídas com cedro do Líbano");
        return this;
    }

    public TemploBuilder AdicionarTeto()
    {
        if (!_templo.TemParedes)
        {
            throw new InvalidOperationException("Não é possível adicionar teto sem paredes");
        }
        
        _templo.TemTeto = true;
        _templo.EtapasConstrucao.Add("Teto construído com vigas de cedro");
        return this;
    }

    public TemploBuilder Mobiliar()
    {
        if (!_templo.TemTeto)
        {
            throw new InvalidOperationException("Não é possível mobiliar sem teto");
        }
        
        _templo.TemMobiliario = true;
        _templo.EtapasConstrucao.Add("Mobiliário sagrado adicionado (altar, candelabro, arca)");
        return this;
    }

    public Templo Construir()
    {
        if (!_templo.TemFundacao)
        {
            throw new InvalidOperationException("Templo deve ter pelo menos uma fundação");
        }

        _templo.Descricao = $"Templo com {_templo.EtapasConstrucao.Count} etapas concluídas";
        return _templo;
    }
} 