using GoFPatterns.Models;

namespace GoFPatterns.Core.Services;

/// <summary>
/// Singleton que armazena e gerencia histórias bíblicas
/// </summary>
public class RepositorioHistoriasBiblicas
{
    private static RepositorioHistoriasBiblicas? _instancia;
    private static readonly object _lock = new();
    private readonly List<HistoriaBiblica> _historias = new();

    private RepositorioHistoriasBiblicas() { }

    public static RepositorioHistoriasBiblicas Instancia
    {
        get
        {
            lock (_lock)
            {
                if (_instancia == null)
                    _instancia = new RepositorioHistoriasBiblicas();
                return _instancia;
            }
        }
    }

    public void Adicionar(HistoriaBiblica historia)
        => _historias.Add(historia);

    public IReadOnlyList<HistoriaBiblica> Listar()
        => _historias.AsReadOnly();
}
