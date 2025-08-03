using GoFPatterns.Core.Interfaces;
using GoFPatterns.Models;
using Microsoft.AspNetCore.Mvc;

namespace GoFPatterns.API.Controllers;

[ApiController]
[Route("api/behavioral-patterns")]
public class BehavioralPatternsController : ControllerBase
{
    private readonly IPatternService _patternService;

    public BehavioralPatternsController(IPatternService patternService)
    {
        _patternService = patternService;
    }

    // Command - Explicação didática
    [HttpGet("command")]
    public ActionResult<object> GetCommandDidatico()
    {
        return Ok(new
        {
            Titulo = "Command com Exemplo da Missão dos Discípulos",
            Versiculo = "Portanto, ide, fazei discípulos de todas as nações... — Mateus 28:19",
            Explicacao = "Assim como Jesus envia comandos aos discípulos para executar missões, o padrão Command separa o objeto que emite o comando daquele que executa, permitindo flexibilidade e histórico de ações.",
            OQueEh = "O Command encapsula uma solicitação como um objeto, permitindo parametrizar clientes com diferentes comandos, enfileirar ou registrar pedidos, e suportar operações de desfazer.",
            ExemploBiblico = "Jesus envia os discípulos para pregar, curar e batizar, cada missão é um 'comando' encapsulado e executado por diferentes discípulos.",
            Codigo = "var enviar = new EnviarEmMissaoCommand(new Discípulo(\"Pedro\"));\nenviar.Executar();",
            Funcionamento = new[] {
                "Cria um objeto comando (EnviarEmMissaoCommand)",
                "Associa o comando a um receptor (Discípulo)",
                "Executor dispara o comando, que pode ser armazenado, repetido ou desfeito"
            },
            Aprendizado = "Como encapsular ações como objetos, permitindo flexibilidade e histórico de comandos, usando o exemplo bíblico da missão dos discípulos."
        });
    }

    [HttpPost("command/exemplo")]
    public ActionResult<object> ExecutarExemploCommand([FromBody] string nomeDiscípulo)
    {
        var command = new EnviarEmMissaoCommand(new Discipulo(nomeDiscípulo));
        var resultado = command.Executar();
        return Ok(new {
            Mensagem = resultado
        });
    }

    // Observer - Explicação didática
    [HttpGet("observer")]
    public ActionResult<object> GetObserverDidatico()
    {
        return Ok(new
        {
            Titulo = "Observer com Exemplo dos Profetas e Seus Discípulos",
            Versiculo = "Eis que eu envio o meu mensageiro, e ele preparará o caminho diante de mim. — Malaquias 3:1",
            Explicacao = "Assim como os profetas anunciam mensagens e seus discípulos observam e reagem, o Observer define uma dependência um-para-muitos entre objetos, onde quando um objeto muda de estado, todos os dependentes são notificados.",
            OQueEh = "O Observer define uma dependência um-para-muitos entre objetos, de modo que quando um objeto muda de estado, todos os seus dependentes são notificados e atualizados automaticamente.",
            ExemploBiblico = "O profeta (Subject) anuncia uma mensagem, e todos os seus discípulos (Observers) são notificados e reagem de acordo com suas responsabilidades.",
            Codigo = "var profeta = new Profeta(\"Jeremias\");\nprofeta.AdicionarObservador(new Discipulo(\"Baruque\"));\nprofeta.AnunciarMensagem(\"Arrependei-vos!\");",
            Funcionamento = new[] {
                "Define um Subject (Profeta) que mantém lista de Observers",
                "Observers se registram para receber notificações",
                "Quando Subject muda, todos os Observers são notificados",
                "Permite acoplamento frouxo entre Subject e Observers"
            },
            Aprendizado = "Como criar dependências um-para-muitos onde objetos são notificados automaticamente, usando o exemplo dos profetas e seus discípulos."
        });
    }

    [HttpPost("observer/exemplo")]
    public ActionResult<object> ExecutarExemploObserver([FromBody] Dictionary<string, object> parametros)
    {
        var nomeProfeta = parametros.ContainsKey("profeta") ? (string)parametros["profeta"] : "Jeremias";
        var mensagem = parametros.ContainsKey("mensagem") ? (string)parametros["mensagem"] : "Arrependei-vos!";
        var discipulos = parametros.ContainsKey("discipulos") ? (List<string>)parametros["discipulos"] : new List<string> { "Baruque", "Ezequiel" };
        
        var profeta = new ProfetaSubject(nomeProfeta);
        
        foreach (var discipulo in discipulos)
        {
            profeta.AdicionarObservador(new DiscipuloObserver(discipulo));
        }
        
        var resultado = profeta.AnunciarMensagem(mensagem);
        
        return Ok(new {
            Profeta = nomeProfeta,
            Mensagem = mensagem,
            Discipulos = discipulos,
            Resultado = resultado
        });
    }

    // Strategy - Explicação didática
    [HttpGet("strategy")]
    public ActionResult<object> GetStrategyDidatico()
    {
        return Ok(new
        {
            Titulo = "Strategy com Exemplo das Diferentes Formas de Oração",
            Versiculo = "Orai sem cessar. — 1 Tessalonicenses 5:17",
            Explicacao = "Assim como existem diferentes formas de oração (adoração, súplica, intercessão), o Strategy permite definir uma família de algoritmos, encapsulá-los e torná-los intercambiáveis.",
            OQueEh = "O Strategy define uma família de algoritmos, encapsula cada um deles e os torna intercambiáveis. Permite que o algoritmo varie independentemente dos clientes que o utilizam.",
            ExemploBiblico = "Diferentes estratégias de oração: adoração, súplica, intercessão, ação de graças. Cada uma tem sua forma específica, mas todas são orações.",
            Codigo = "var oracao = new Oracao(new EstrategiaAdoracao());\noracao.Executar();\noracao.DefinirEstrategia(new EstrategiaSuplica());\noracao.Executar();",
            Funcionamento = new[] {
                "Define uma interface comum para todas as estratégias",
                "Cada estratégia implementa a interface de forma específica",
                "O contexto pode trocar de estratégia dinamicamente",
                "Permite algoritmos intercambiáveis"
            },
            Aprendizado = "Como encapsular algoritmos e torná-los intercambiáveis, usando o exemplo das diferentes formas de oração."
        });
    }

    [HttpPost("strategy/exemplo")]
    public ActionResult<object> ExecutarExemploStrategy([FromBody] Dictionary<string, object> parametros)
    {
        var tipoOracao = parametros.ContainsKey("tipo") ? (string)parametros["tipo"] : "adoracao";
        var oracao = new Oracao();
        
        switch (tipoOracao.ToLower())
        {
            case "adoracao":
                oracao.DefinirEstrategia(new EstrategiaAdoracao());
                break;
            case "suplica":
                oracao.DefinirEstrategia(new EstrategiaSuplica());
                break;
            case "intercessao":
                oracao.DefinirEstrategia(new EstrategiaIntercessao());
                break;
            case "acao_graças":
                oracao.DefinirEstrategia(new EstrategiaAcaoGracas());
                break;
        }
        
        var resultado = oracao.Executar();
        
        return Ok(new {
            TipoOracao = tipoOracao,
            Estrategia = oracao.EstrategiaAtual.GetType().Name,
            Resultado = resultado
        });
    }

    // Template Method - Explicação didática
    [HttpGet("template-method")]
    public ActionResult<object> GetTemplateMethodDidatico()
    {
        return Ok(new
        {
            Titulo = "Template Method com Exemplo dos Rituais do Templo",
            Versiculo = "Tudo tem o seu tempo determinado, e há tempo para todo o propósito debaixo do céu. — Eclesiastes 3:1",
            Explicacao = "Assim como os rituais do templo seguem uma sequência específica mas permitem variações, o Template Method define o esqueleto de um algoritmo, delegando alguns passos para subclasses.",
            OQueEh = "O Template Method define o esqueleto de um algoritmo em uma operação, adiando alguns passos para subclasses. Permite que subclasses redefinam certos passos de um algoritmo sem alterar sua estrutura.",
            ExemploBiblico = "Todos os rituais do templo seguem uma sequência: purificação, oferta, oração, bênção. Mas cada ritual tem suas variações específicas.",
            Codigo = "var ritual = new RitualOfertaQueimada();\nritual.ExecutarRitual();\n// Executa: Purificar -> PrepararOferta -> Orar -> Abençoar",
            Funcionamento = new[] {
                "Define um template (esqueleto) do algoritmo",
                "Alguns passos são fixos (purificação, bênção)",
                "Outros passos são variáveis (oferta específica)",
                "Subclasses implementam os passos variáveis"
            },
            Aprendizado = "Como definir algoritmos com passos fixos e variáveis, usando o exemplo dos rituais do templo."
        });
    }

    [HttpPost("template-method/exemplo")]
    public ActionResult<object> ExecutarExemploTemplateMethod([FromBody] Dictionary<string, object> parametros)
    {
        var tipoRitual = parametros.ContainsKey("ritual") ? (string)parametros["ritual"] : "oferta_queimada";
        RitualBase ritual;
        
        switch (tipoRitual.ToLower())
        {
            case "oferta_queimada":
                ritual = new RitualOfertaQueimada();
                break;
            case "oferta_paz":
                ritual = new RitualOfertaPaz();
                break;
            case "oferta_pecado":
                ritual = new RitualOfertaPecado();
                break;
            default:
                ritual = new RitualOfertaQueimada();
                break;
        }
        
        var resultado = ritual.ExecutarRitual();
        
        return Ok(new {
            TipoRitual = tipoRitual,
            Passos = resultado.Passos,
            Resultado = resultado.Mensagem
        });
    }
}
