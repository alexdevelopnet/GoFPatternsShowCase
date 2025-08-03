namespace GoFPatterns.Core.Services;
using System.Collections.Generic;

/// <summary>
/// Singleton que representa a única Arca de Noé possível
/// </summary>
public class ArcaDeNoe
{
    private static ArcaDeNoe? _instancia;
    private static readonly object _lock = new();
    private readonly List<string> _passageiros = new();

    private ArcaDeNoe() { }

    public static ArcaDeNoe Instancia
    {
        get
        {
            lock (_lock)
            {
                if (_instancia == null)
                    _instancia = new ArcaDeNoe();
                return _instancia;
            }
        }
    }

    public void Embarcar(string nome)
        => _passageiros.Add(nome);

    public IReadOnlyList<string> ListarPassageiros()
        => _passageiros.AsReadOnly();
}
