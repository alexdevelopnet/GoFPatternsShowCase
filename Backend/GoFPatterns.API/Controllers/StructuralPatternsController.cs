using GoFPatterns.Core.Interfaces;
using GoFPatterns.Models;
using Microsoft.AspNetCore.Mvc;

namespace GoFPatterns.API.Controllers;

[ApiController]
[Route("api/structural-patterns")]
public class StructuralPatternsController : ControllerBase
{
    private readonly IPatternService _patternService;

    public StructuralPatternsController(IPatternService patternService)
    {
        _patternService = patternService;
    }

    // Adapter - Explicação didática
    [HttpGet("adapter")]
    public ActionResult<object> GetAdapterDidatico()
    {
        return Ok(new
        {
            Titulo = "Adapter com Exemplo de José no Egito",
            Versiculo = "E disseram a Faraó: Temos ouvido dizer que tu sabes interpretar sonhos. — Gênesis 41:15",
            Explicacao = "Assim como o Adapter converte a interface de uma classe em outra esperada pelo cliente, José atua como intérprete dos sonhos, adaptando a mensagem de Deus ao contexto do Faraó.",
            OQueEh = "O Adapter permite que classes com interfaces incompatíveis trabalhem juntas, convertendo a interface de uma classe na interface esperada pelo cliente.",
            ExemploBiblico = "José interpreta sonhos para Faraó, traduzindo a mensagem divina para a linguagem e necessidade egípcia.",
            Codigo = "var farao = new FaraoEgito();\nvar jose = new InterpreteAdapter(new MensagemDeus());\nfarao.ReceberMensagem(jose);",
            Funcionamento = new[] {
                "Cliente espera uma interface (Faraó quer entender sonhos)",
                "Adapter traduz a interface (José interpreta)",
                "Classe adaptada fornece a funcionalidade real (MensagemDeus)"
            },
            Aprendizado = "Como adaptar interfaces e integrar sistemas diferentes, usando o exemplo de José como intérprete no Egito."
        });
    }

    [HttpPost("adapter/exemplo")]
    public ActionResult<object> ExecutarExemploAdapter([FromBody] string sonho)
    {
        var farao = new FaraoEgito();
        var jose = new InterpreteAdapter(new MensagemDeus());
        var resultado = farao.ReceberMensagem(jose, sonho);
        return Ok(new {
            Mensagem = resultado
        });
    }

    // Bridge - Explicação didática
    [HttpGet("bridge")]
    public ActionResult<object> GetBridgeDidatico()
    {
        return Ok(new
        {
            Titulo = "Bridge com Exemplo dos Dons Espirituais",
            Versiculo = "Há diversidade de dons, mas o Espírito é o mesmo. — 1 Coríntios 12:4",
            Explicacao = "Assim como os dons espirituais são independentes das pessoas que os exercem, o Bridge desacopla uma abstração de sua implementação, permitindo que ambas variem independentemente.",
            OQueEh = "O Bridge desacopla uma abstração de sua implementação, permitindo que ambas possam variar independentemente. É útil quando você quer evitar um vínculo permanente entre a abstração e sua implementação.",
            ExemploBiblico = "Os dons espirituais (profecia, ensino, cura) são independentes dos ministérios (apóstolo, profeta, evangelista). Um dom pode ser exercido por diferentes ministérios.",
            Codigo = "var apostolo = new Apostolo(new DomProfecia());\nvar profeta = new Profeta(new DomEnsino());\nvar evangelista = new Evangelista(new DomCura());",
            Funcionamento = new[] {
                "Define uma abstração (Ministério) e uma implementação (Dom)",
                "A abstração contém uma referência à implementação",
                "Ambas podem variar independentemente",
                "Evita herança rígida entre abstração e implementação"
            },
            Aprendizado = "Como desacoplar abstração de implementação, permitindo flexibilidade, usando o exemplo dos dons espirituais."
        });
    }

    [HttpPost("bridge/exemplo")]
    public ActionResult<object> ExecutarExemploBridge([FromBody] Dictionary<string, object> parametros)
    {
        var ministrio = parametros.ContainsKey("ministrio") ? (string)parametros["ministrio"] : "Apostolo";
        var dom = parametros.ContainsKey("dom") ? (string)parametros["dom"] : "Profecia";
        
        var ministro = MinisterioFactory.CriarMinistro(ministrio, dom);
        var resultado = ministro.ExercerMinisterio();
        
        return Ok(new {
            Ministro = ministro.GetType().Name,
            Dom = dom,
            Resultado = resultado
        });
    }

    // Composite - Explicação didática
    [HttpGet("composite")]
    public ActionResult<object> GetCompositeDidatico()
    {
        return Ok(new
        {
            Titulo = "Composite com Exemplo da Igreja como Corpo de Cristo",
            Versiculo = "Porque, assim como o corpo é um, e tem muitos membros, e todos os membros do corpo, sendo muitos, são um só corpo, assim é Cristo também. — 1 Coríntios 12:12",
            Explicacao = "Assim como a igreja é composta de membros individuais e grupos, o Composite permite tratar objetos individuais e composições de objetos de forma uniforme.",
            OQueEh = "O Composite compõe objetos em estruturas de árvore para representar hierarquias parte-todo. Permite que os clientes tratem objetos individuais e composições de objetos uniformemente.",
            ExemploBiblico = "A igreja é um corpo com muitos membros: indivíduos (olho, mão) e grupos (famílias, ministérios) formam uma estrutura hierárquica unificada.",
            Codigo = "var igreja = new Igreja();\nigreja.Adicionar(new Membro(\"João\"));\nigreja.Adicionar(new Ministerio(\"Louvor\"));\nigreja.Adicionar(new Membro(\"Maria\"));",
            Funcionamento = new[] {
                "Define uma interface comum para objetos individuais e compostos",
                "Objetos compostos podem conter outros objetos",
                "Clientes tratam objetos individuais e compostos uniformemente",
                "Permite estruturas hierárquicas flexíveis"
            },
            Aprendizado = "Como criar estruturas hierárquicas onde objetos individuais e compostos são tratados uniformemente, usando o exemplo do corpo de Cristo."
        });
    }

    [HttpPost("composite/exemplo")]
    public ActionResult<object> ExecutarExemploComposite([FromBody] Dictionary<string, object> parametros)
    {
        var igreja = new Igreja("Igreja Local");
        
        if (parametros.ContainsKey("membros"))
        {
            var membros = (List<string>)parametros["membros"];
            foreach (var membro in membros)
            {
                igreja.Adicionar(new Membro(membro));
            }
        }
        
        if (parametros.ContainsKey("ministerios"))
        {
            var ministerios = (List<string>)parametros["ministerios"];
            foreach (var ministerio in ministerios)
            {
                var min = new MinisterioIgreja(ministerio);
                igreja.Adicionar(min);
            }
        }
        
        var resultado = igreja.ExecutarMinisterio();
        
        return Ok(new {
            Igreja = igreja.Nome,
            Estrutura = igreja.ListarEstrutura(),
            Resultado = resultado
        });
    }

    // Decorator - Explicação didática
    [HttpGet("decorator")]
    public ActionResult<object> GetDecoratorDidatico()
    {
        return Ok(new
        {
            Titulo = "Decorator com Exemplo das Vestes do Sumo Sacerdote",
            Versiculo = "E farás vestes sagradas a Arão, teu irmão, para glória e ornamento. — Êxodo 28:2",
            Explicacao = "Assim como o sumo sacerdote usa vestes especiais com diferentes ornamentos, o Decorator permite adicionar responsabilidades a objetos individuais dinamicamente.",
            OQueEh = "O Decorator permite adicionar responsabilidades a objetos individuais dinamicamente, sem afetar outros objetos da mesma classe. Fornece uma alternativa flexível à herança para estender funcionalidade.",
            ExemploBiblico = "O sumo sacerdote usa vestes básicas decoradas com: peitoral, turban, cinto, cada um adicionando funcionalidade específica.",
            Codigo = "var sacerdote = new SumoSacerdote();\nsacerdote = new PeitoralDecorator(sacerdote);\nsacerdote = new TurbanDecorator(sacerdote);\nsacerdote.ExecutarRitual();",
            Funcionamento = new[] {
                "Define uma interface comum para objetos e decoradores",
                "Decoradores implementam a mesma interface",
                "Decoradores contêm referência ao objeto decorado",
                "Permite adicionar funcionalidades dinamicamente"
            },
            Aprendizado = "Como adicionar responsabilidades a objetos dinamicamente, usando o exemplo das vestes do sumo sacerdote."
        });
    }

    [HttpPost("decorator/exemplo")]
    public ActionResult<object> ExecutarExemploDecorator([FromBody] Dictionary<string, object> parametros)
    {
        Sacerdote sacerdote = new SumoSacerdote();
        var decoradores = parametros.ContainsKey("decoradores") ? (List<string>)parametros["decoradores"] : new List<string>();
        
        foreach (var decorador in decoradores)
        {
            switch (decorador.ToLower())
            {
                case "peitoral":
                    sacerdote = new PeitoralDecorator(sacerdote);
                    break;
                case "turban":
                    sacerdote = new TurbanDecorator(sacerdote);
                    break;
                case "cinto":
                    sacerdote = new CintoDecorator(sacerdote);
                    break;
            }
        }
        
        var resultado = sacerdote.ExecutarRitual();
        
        return Ok(new {
            Sacerdote = sacerdote.GetType().Name,
            Decoradores = decoradores,
            Resultado = resultado
        });
    }
}
