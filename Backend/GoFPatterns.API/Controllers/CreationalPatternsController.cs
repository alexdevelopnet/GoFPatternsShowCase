using GoFPatterns.Core.Interfaces;
using GoFPatterns.Core.Services;
using GoFPatterns.Models;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;

namespace GoFPatterns.API.Controllers;

[ApiController]
[Route("api/creational-patterns")]
public class CreationalPatternsController : ControllerBase
{
    private readonly IPatternService _patternService;

    public CreationalPatternsController(IPatternService patternService)
    {
        _patternService = patternService;
    }

    // Factory Method - Explicação didática
    [HttpGet("factory-method")]
    public ActionResult<object> GetFactoryMethodDidatico()
    {
        return Ok(new
        {
            Titulo = "Factory Method com Exemplo de Chamados de Profetas",
            Versiculo = "Antes que te formasse no ventre, eu te conheci; e, antes que saísses da madre, te santifiquei; às nações te dei por profeta. — Jeremias 1:5",
            Explicacao = "Assim como Deus chama diferentes profetas para missões específicas, o Factory Method permite criar objetos especializados sem acoplar o código à classe concreta.",
            OQueEh = "O Factory Method define uma interface para criar um objeto, mas permite que as subclasses decidam qual classe instanciar. O padrão Factory Method permite adiar a instanciação para subclasses.",
            ExemploBiblico = "Deus chama Moisés, Samuel, Jeremias e outros de formas diferentes, mas todos são 'profetas' criados por um mesmo 'Criador'.",
            Codigo = "Profeta profeta = CriadorDeProfetas.Criar(\"Jeremias\");\nprofeta.AnunciarMissao();",
            Funcionamento = new[] {
                "Define um método de criação abstrato (Criar)",
                "Cada subclasse decide qual objeto concreto criar (Moisés, Samuel, Jeremias)",
                "O código cliente trabalha apenas com a interface comum (Profeta)"
            },
            Aprendizado = "Como criar objetos especializados de forma flexível, usando exemplos de chamados bíblicos."
        });
    }

    [HttpPost("factory-method/exemplo")]
    public ActionResult<object> ExecutarExemploFactoryMethod([FromBody] string nomeProfeta)
    {
        var profeta = CriadorDeProfetas.Criar(nomeProfeta);
        return Ok(new {
            Mensagem = profeta.AnunciarMissao(),
            Tipo = profeta.GetType().Name
        });
    }

    // Abstract Factory - Explicação didática
    [HttpGet("abstract-factory-didatico")]
    public ActionResult<object> GetAbstractFactoryDidatico()
    {
        return Ok(new
        {
            Titulo = "Abstract Factory com Exemplo das Pragas do Egito",
            Versiculo = "E estendeu Moisés a sua vara sobre a terra do Egito, e o Senhor trouxe gafanhotos... — Êxodo 10:13",
            Explicacao = "Assim como Deus envia diferentes pragas (séries de eventos) ao Egito, cada uma com características próprias, o Abstract Factory permite criar famílias de objetos relacionados.",
            OQueEh = "O Abstract Factory fornece uma interface para criar famílias de objetos relacionados sem especificar suas classes concretas.",
            ExemploBiblico = "Cada praga é composta por elementos diferentes (gafanhotos, rãs, sangue), mas todas são criadas por uma 'Fábrica de Pragas'.",
            Codigo = "var fabrica = new FabricaDePragasEgito();\nvar praga = fabrica.CriarPraga(\"Gafanhotos\");\npraga.AtingirEgito();",
            Funcionamento = new[] {
                "Define uma interface para criar famílias de objetos (FabricaDePragas)",
                "Cada fábrica concreta cria uma família específica de pragas",
                "O cliente usa apenas a interface abstrata"
            },
            Aprendizado = "Como criar famílias de objetos relacionados, usando o exemplo das pragas do Egito."
        });
    }

    [HttpPost("abstract-factory/exemplo")]
    public ActionResult<object> ExecutarExemploAbstractFactory([FromBody] string tipoPraga)
    {
        var fabrica = new FabricaDePragasEgito();
        var praga = fabrica.CriarPraga(tipoPraga);
        return Ok(new {
            Mensagem = praga.AtingirEgito(),
            Tipo = praga.GetType().Name
        });
    }

    // Singleton - Explicação didática
    [HttpGet("singleton")]
    public ActionResult<object> GetSingletonDidatico()
    {
        return Ok(new
        {
            Titulo = "Singleton com Exemplo de Histórias da Bíblia",
            Versiculo = "Ouve, Israel, o Senhor nosso Deus é o único Senhor. — Deuteronômio 6:4",
            Explicacao = "Assim como o Singleton garante uma única instância, a Bíblia afirma que só há um Deus verdadeiro.",
            OQueEh = "O Singleton garante que uma classe tenha apenas uma instância e fornece um ponto global de acesso a ela. É útil quando você precisa de um único objeto compartilhado em todo o sistema.",
            Exemplos = new[] {
                new {
                    Nome = "Repositório de Histórias Bíblicas",
                    Descricao = "Singleton que centraliza histórias bíblicas, assim como a Bíblia é a fonte única da verdade.",
                    Versiculo = "Santifica-os na verdade; a tua palavra é a verdade. — João 17:17",
                    Codigo = "var repo = RepositorioHistoriasBiblicas.Instancia;\nrepo.Adicionar(new HistoriaBiblica { Titulo = \"A Criação\", Referencia = \"Gênesis 1\", Resumo = \"Deus cria o mundo em 6 dias\" });\nvar todas = repo.Listar();"
                },
                new {
                    Nome = "A Arca de Noé (Analogia)",
                    Descricao = "Só existe uma arca, todos embarcam nela. Não é possível criar outra arca.",
                    Versiculo = "Entraram na arca com Noé, dois a dois de toda carne em que havia espírito de vida. — Gênesis 7:15",
                    Codigo = "var arca1 = ArcaDeNoe.Instancia;\narca1.Embarcar(\"Noé\");\nvar arca2 = ArcaDeNoe.Instancia;\narca2.Embarcar(\"Pomba\");\n// arca1 e arca2 são a mesma instância? {object.ReferenceEquals(arca1, arca2)}"
                }
            },
            Funcionamento = new[] {
                "Só existe uma instância (construtor privado)",
                "Acesso global via Instancia",
                "Todos usam o mesmo objeto"
            },
            Aprendizado = "Como garantir uma única instância de um objeto compartilhado e centralizar dados usando Singleton."
        });
    }

    /// <summary>
    /// Executa exemplos didáticos de Singleton: adicionar histórias bíblicas ou embarcar passageiros na arca.
    /// </summary>
    [HttpPost("singleton/exemplo-historias")]
    public ActionResult<object> ExecutarExemploHistorias([FromBody] HistoriaBiblica historia)
    {
        var repo = GoFPatterns.Core.Services.RepositorioHistoriasBiblicas.Instancia;
        repo.Adicionar(historia);
        return Ok(new {
            Mensagem = $"História '{historia.Titulo}' adicionada ao repositório Singleton.",
            Todas = repo.Listar()
        });
    }

    [HttpPost("singleton/exemplo-arca")]
    public ActionResult<object> ExecutarExemploArca([FromBody] string passageiro)
    {
        var arca = GoFPatterns.Core.Services.ArcaDeNoe.Instancia;
        arca.Embarcar(passageiro);
        return Ok(new {
            Mensagem = $"{passageiro} embarcou na Arca Singleton!",
            Passageiros = arca.ListarPassageiros(),
            MesmaInstancia = object.ReferenceEquals(arca, GoFPatterns.Core.Services.ArcaDeNoe.Instancia)
        });
    }

    // Abstract Factory
    [HttpGet("abstract-factory")]
    public async Task<ActionResult<PatternModel>> GetAbstractFactory()
    {
        var pattern = await _patternService.GetPatternByIdAsync(3);
        if (pattern == null)
            return NotFound("Abstract Factory não encontrado");
        return Ok(pattern);
    }

    [HttpPost("abstract-factory/execute")]
    public async Task<ActionResult<ExecutionResult>> ExecuteAbstractFactory([FromBody] Dictionary<string, object>? parameters = null)
    {
        var request = new PatternExecutionRequest { PatternId = 3, Parameters = parameters ?? new Dictionary<string, object>() };
        var result = await _patternService.ExecutePatternAsync(request);
        if (!result.Success)
            return BadRequest(result);
        return Ok(result);
    }

    // Builder - Explicação didática
    [HttpGet("builder")]
    public ActionResult<object> GetBuilderDidatico()
    {
        return Ok(new
        {
            Titulo = "Builder com Exemplo da Construção do Templo de Salomão",
            Versiculo = "E edificou Salomão a casa do Senhor em Jerusalém... — 2 Crônicas 3:1",
            Explicacao = "Assim como o Templo foi construído passo a passo com materiais específicos, o Builder permite construir objetos complexos de forma gradual, controlando cada etapa do processo.",
            OQueEh = "O Builder separa a construção de um objeto complexo de sua representação, permitindo que o mesmo processo de construção crie diferentes representações.",
            ExemploBiblico = "Salomão constrói o Templo etapa por etapa: fundação, paredes, teto, mobiliário, cada fase com materiais específicos (ouro, cedro, pedras).",
            Codigo = "var templo = new TemploBuilder()\n    .ConstruirFundacao()\n    .AdicionarParedes()\n    .AdicionarTeto()\n    .Mobiliar()\n    .Construir();",
            Funcionamento = new[] {
                "Define uma interface para construir o objeto (TemploBuilder)",
                "Permite construir o objeto passo a passo",
                "Cada método retorna o builder para encadeamento",
                "Método final retorna o objeto construído"
            },
            Aprendizado = "Como construir objetos complexos de forma gradual e controlada, usando o exemplo da construção do Templo de Salomão."
        });
    }

    [HttpPost("builder/exemplo")]
    public ActionResult<object> ExecutarExemploBuilder([FromBody] Dictionary<string, object> parametros)
    {
        var temploBuilder = new TemploBuilder();
        
        if (parametros.ContainsKey("fundacao") && (bool)parametros["fundacao"])
            temploBuilder.ConstruirFundacao();
            
        if (parametros.ContainsKey("paredes") && (bool)parametros["paredes"])
            temploBuilder.AdicionarParedes();
            
        if (parametros.ContainsKey("teto") && (bool)parametros["teto"])
            temploBuilder.AdicionarTeto();
            
        if (parametros.ContainsKey("mobiliar") && (bool)parametros["mobiliar"])
            temploBuilder.Mobiliar();
            
        var templo = temploBuilder.Construir();
        
        return Ok(new {
            Mensagem = $"Templo construído com: {templo.Descricao}",
            Etapas = templo.EtapasConstrucao
        });
    }

    // Prototype - Explicação didática
    [HttpGet("prototype")]
    public ActionResult<object> GetPrototypeDidatico()
    {
        return Ok(new
        {
            Titulo = "Prototype com Exemplo da Multiplicação dos Pães",
            Versiculo = "E tomando os cinco pães e os dois peixes, e olhando para o céu, abençoou-os, e partiu-os... — Lucas 9:16",
            Explicacao = "Assim como Jesus multiplicou os pães criando cópias do original, o Prototype permite criar novos objetos clonando um protótipo existente, evitando a necessidade de conhecer suas classes concretas.",
            OQueEh = "O Prototype especifica os tipos de objetos a serem criados usando uma instância protótipo, e cria novos objetos clonando esse protótipo.",
            ExemploBiblico = "Jesus pega um pão, abençoa e multiplica, criando muitos pães idênticos a partir de um único protótipo.",
            Codigo = "var paoOriginal = new Pao(\"Pão da Vida\");\nvar paoClone = paoOriginal.Clone();\npaoClone.Multiplicar();",
            Funcionamento = new[] {
                "Define uma interface para clonar objetos (ICloneable)",
                "Cada classe implementa sua própria lógica de clonagem",
                "O cliente pode criar novos objetos sem conhecer suas classes",
                "Permite criar objetos complexos de forma eficiente"
            },
            Aprendizado = "Como criar novos objetos clonando protótipos existentes, usando o exemplo da multiplicação dos pães por Jesus."
        });
    }

    [HttpPost("prototype/exemplo")]
    public ActionResult<object> ExecutarExemploPrototype([FromBody] Dictionary<string, object> parametros)
    {
        var quantidade = parametros.ContainsKey("quantidade") ? (int)parametros["quantidade"] : 5;
        var paoOriginal = new Pao("Pão da Vida");
        var paes = new List<Pao>();
        
        for (int i = 0; i < quantidade; i++)
        {
            var paoClone = (Pao)paoOriginal.Clone();
            paoClone.Multiplicar();
            paes.Add(paoClone);
        }
        
        return Ok(new {
            Mensagem = $"Multiplicados {quantidade} pães a partir do original",
            Pães = paes.Select(p => p.Descricao).ToList()
        });
    }
}
