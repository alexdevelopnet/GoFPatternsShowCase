using GoFPatterns.Models;

namespace GoFPatterns.Core.Services;

public static class CriadorDeProfetas
{
    public static Profeta Criar(string nome)
    {
        return nome.ToLower() switch
        {
            "moisés" or "moises" => new Moises(),
            "samuel" => new Samuel(),
            "jeremias" => new Jeremias(),
            _ => new Jeremias() // padrão didático
        };
    }
}
