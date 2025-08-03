using GoFPatterns.Models;

namespace GoFPatterns.Core.Services;

public class FabricaDePragasEgito
{
    public Praga CriarPraga(string tipo)
    {
        return tipo.ToLower() switch
        {
            "gafanhotos" => new PragaDeGafanhotos(),
            "rãs" or "ras" => new PragaDeRas(),
            "sangue" => new PragaDeSangue(),
            _ => new PragaDeGafanhotos() // padrão didático
        };
    }
}
