using GoFPatterns.Core.Interfaces;
using GoFPatterns.Models;
using System.Diagnostics;

namespace GoFPatterns.Core.Services;

public class PatternService : IPatternService
{
    private readonly List<PatternModel> _patterns;

    public PatternService()
    {
        _patterns = InitializePatterns();
    }

    public async Task<IEnumerable<PatternModel>> GetAllPatternsAsync()
    {
        return await Task.FromResult(_patterns);
    }

    public async Task<IEnumerable<PatternModel>> GetPatternsByCategoryAsync(PatternCategory category)
    {
        var patterns = _patterns.Where(p => p.Category == category);
        return await Task.FromResult(patterns);
    }

    public async Task<PatternModel?> GetPatternByIdAsync(int id)
    {
        var pattern = _patterns.FirstOrDefault(p => p.Id == id);
        return await Task.FromResult(pattern);
    }

    public async Task<ExecutionResult> ExecutePatternAsync(PatternExecutionRequest request)
    {
        var stopwatch = Stopwatch.StartNew();
        
        try
        {
            var pattern = await GetPatternByIdAsync(request.PatternId);
            if (pattern == null)
            {
                return new ExecutionResult
                {
                    Success = false,
                    ErrorMessage = "Padrão não encontrado",
                    ExecutionTime = stopwatch.Elapsed
                };
            }

            // Simula execução do padrão
            var output = await SimulatePatternExecution(pattern, request.Parameters);
            
            stopwatch.Stop();
            
            return new ExecutionResult
            {
                Success = true,
                Output = output,
                ExecutionTime = stopwatch.Elapsed,
                Data = new Dictionary<string, object>
                {
                    ["patternName"] = pattern.Name,
                    ["category"] = pattern.Category.ToString(),
                    ["biblicalTheme"] = pattern.BiblicalTheme
                }
            };
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            return new ExecutionResult
            {
                Success = false,
                ErrorMessage = ex.Message,
                ExecutionTime = stopwatch.Elapsed
            };
        }
    }

    public async Task<CodeExample> GetPatternCodeAsync(int patternId)
    {
        var pattern = await GetPatternByIdAsync(patternId);
        if (pattern == null)
        {
            return new CodeExample();
        }

        return new CodeExample
        {
            Language = "csharp",
            Code = pattern.Implementation,
            Description = $"Implementação do padrão {pattern.Name} - {pattern.BiblicalTheme}",
            HighlightLines = new List<string> { "1", "5", "10" }
        };
    }

    public async Task<IEnumerable<string>> GetPatternCategoriesAsync()
    {
        var categories = Enum.GetNames<PatternCategory>();
        return await Task.FromResult(categories);
    }

    private async Task<string> SimulatePatternExecution(PatternModel pattern, Dictionary<string, object> parameters)
    {
        // Simula delay de execução
        await Task.Delay(500);
        
        return pattern.Category switch
        {
            PatternCategory.Creational => $"✅ Padrão Criacional '{pattern.Name}' executado com sucesso!\n" +
                                        $"📖 Tema Bíblico: {pattern.BiblicalTheme}\n" +
                                        $"📜 Versículo: {pattern.BiblicalVerse}\n" +
                                        $"🔧 Objeto criado usando o padrão {pattern.Name}",
            
            PatternCategory.Structural => $"✅ Padrão Estrutural '{pattern.Name}' executado com sucesso!\n" +
                                        $"📖 Tema Bíblico: {pattern.BiblicalTheme}\n" +
                                        $"📜 Versículo: {pattern.BiblicalVerse}\n" +
                                        $"🏗️ Estrutura organizada usando o padrão {pattern.Name}",
            
            PatternCategory.Behavioral => $"✅ Padrão Comportamental '{pattern.Name}' executado com sucesso!\n" +
                                        $"📖 Tema Bíblico: {pattern.BiblicalTheme}\n" +
                                        $"📜 Versículo: {pattern.BiblicalVerse}\n" +
                                        $"⚡ Comportamento implementado usando o padrão {pattern.Name}",
            
            _ => $"Padrão {pattern.Name} executado"
        };
    }

    private List<PatternModel> InitializePatterns()
    {
        return new List<PatternModel>
        {
            // Criacionais
            new PatternModel
            {
                Id = 1,
                Name = "Factory Method",
                Description = "Cria objetos sem especificar suas classes concretas",
                BiblicalTheme = "Impressão de Versículos",
                BiblicalVerse = "Toda Escritura é inspirada por Deus - 2 Timóteo 3:16",
                Category = PatternCategory.Creational,
                Intent = "Criar objetos sem especificar a classe exata",
                Structure = "Creator -> ConcreteCreator -> Product -> ConcreteProduct",
                Participants = new List<string> { "Creator", "ConcreteCreator", "Product", "ConcreteProduct" },
                Implementation = @"public abstract class VersiculoCreator
{
    public abstract IVersiculo CriarVersiculo();
    
    public string ImprimirVersiculo()
    {
        var versiculo = CriarVersiculo();
        return versiculo.ObterTexto();
    }
}

public class VersiculoAntigoTestamentoCreator : VersiculoCreator
{
    public override IVersiculo CriarVersiculo()
    {
        return new VersiculoAntigoTestamento();
    }
}",
                Example = "Criação de diferentes tipos de versículos bíblicos"
            },
            new PatternModel
            {
                Id = 2,
                Name = "Singleton",
                Description = "Garante uma única instância de uma classe",
                BiblicalTheme = "Arca de Noé",
                BiblicalVerse = "Faze para ti uma arca - Gênesis 6:14",
                Category = PatternCategory.Creational,
                Intent = "Garantir que uma classe tenha apenas uma instância",
                Structure = "Singleton -> Instance",
                Participants = new List<string> { "Singleton" },
                Implementation = @"public sealed class ArcaDeNoe
{
    private static ArcaDeNoe? _instance;
    private static readonly object _lock = new object();
    
    private ArcaDeNoe() { }
    
    public static ArcaDeNoe Instance
    {
        get
        {
            if (_instance == null)
            {
                lock (_lock)
                {
                    if (_instance == null)
                        _instance = new ArcaDeNoe();
                }
            }
            return _instance;
        }
    }
}",
                Example = "Apenas uma arca pode existir"
            },
            new PatternModel
            {
                Id = 3,
                Name = "Abstract Factory",
                Description = "Cria famílias de objetos relacionados",
                BiblicalTheme = "Testamentos",
                BiblicalVerse = "Eis que dias vêm, diz o Senhor, em que farei um concerto novo - Jeremias 31:31",
                Category = PatternCategory.Creational,
                Intent = "Criar famílias de objetos relacionados",
                Structure = "AbstractFactory -> ConcreteFactory -> AbstractProduct -> ConcreteProduct",
                Participants = new List<string> { "AbstractFactory", "ConcreteFactory", "AbstractProduct", "ConcreteProduct" },
                Implementation = @"public abstract class TestamentoFactory
{
    public abstract ILivro CriarLivro();
    public abstract IPersonagem CriarPersonagem();
}

public class AntigoTestamentoFactory : TestamentoFactory
{
    public override ILivro CriarLivro() => new LivroAntigoTestamento();
    public override IPersonagem CriarPersonagem() => new PersonagemAntigoTestamento();
}",
                Example = "Criação de elementos do Antigo e Novo Testamento"
            },

            // Estruturais
            new PatternModel
            {
                Id = 8,
                Name = "Adapter",
                Description = "Permite que classes incompatíveis trabalhem juntas",
                BiblicalTheme = "Paulo adaptando a mensagem",
                BiblicalVerse = "Fiz-me fraco para com os fracos, para ganhar os fracos - 1 Coríntios 9:22",
                Category = PatternCategory.Structural,
                Intent = "Permitir que interfaces incompatíveis trabalhem juntas",
                Structure = "Target -> Adapter -> Adaptee",
                Participants = new List<string> { "Target", "Adapter", "Adaptee" },
                Implementation = @"public interface IMensagem
{
    string ObterMensagem();
}

public class MensagemGrega
{
    public string GetGreekMessage() => ""Χριστός ανέστη"";
}

public class AdaptadorMensagem : IMensagem
{
    private readonly MensagemGrega _mensagemGrega;
    
    public AdaptadorMensagem(MensagemGrega mensagemGrega)
    {
        _mensagemGrega = mensagemGrega;
    }
    
    public string ObterMensagem()
    {
        return ""Cristo ressuscitou - "" + _mensagemGrega.GetGreekMessage();
    }
}",
                Example = "Paulo adaptando sua mensagem para diferentes culturas"
            },

            // Comportamentais
            new PatternModel
            {
                Id = 15,
                Name = "Command",
                Description = "Encapsula uma solicitação como um objeto",
                BiblicalTheme = "Milagres de Jesus",
                BiblicalVerse = "Levanta-te, toma o teu leito e anda - João 5:8",
                Category = PatternCategory.Behavioral,
                Intent = "Encapsular uma solicitação como um objeto",
                Structure = "Command -> ConcreteCommand -> Receiver -> Invoker",
                Participants = new List<string> { "Command", "ConcreteCommand", "Receiver", "Invoker" },
                Implementation = @"public interface IComando
{
    void Executar();
    void Desfazer();
}

public class ComandoCura : IComando
{
    private readonly Pessoa _pessoa;
    
    public ComandoCura(Pessoa pessoa)
    {
        _pessoa = pessoa;
    }
    
    public void Executar()
    {
        _pessoa.Curar();
    }
    
    public void Desfazer()
    {
        _pessoa.Adoecer();
    }
}",
                Example = "Jesus executando milagres como comandos"
            }
        };
    }
}
