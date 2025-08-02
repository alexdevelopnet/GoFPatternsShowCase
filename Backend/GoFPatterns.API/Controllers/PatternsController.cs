using GoFPatterns.Core.Interfaces;
using GoFPatterns.Models;
using Microsoft.AspNetCore.Mvc;

namespace GoFPatterns.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PatternsController : ControllerBase
{
    private readonly IPatternService _patternService;

    public PatternsController(IPatternService patternService)
    {
        _patternService = patternService;
    }

    /// <summary>
    /// Obtém todos os padrões GoF
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<PatternModel>>> GetAllPatterns()
    {
        var patterns = await _patternService.GetAllPatternsAsync();
        return Ok(patterns);
    }

    /// <summary>
    /// Obtém padrões por categoria
    /// </summary>
    [HttpGet("category/{category}")]
    public async Task<ActionResult<IEnumerable<PatternModel>>> GetPatternsByCategory(PatternCategory category)
    {
        var patterns = await _patternService.GetPatternsByCategoryAsync(category);
        return Ok(patterns);
    }

    /// <summary>
    /// Obtém um padrão específico por ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<PatternModel>> GetPatternById(int id)
    {
        var pattern = await _patternService.GetPatternByIdAsync(id);
        
        if (pattern == null)
        {
            return NotFound($"Padrão com ID {id} não encontrado");
        }

        return Ok(pattern);
    }

    /// <summary>
    /// Executa um padrão específico
    /// </summary>
    [HttpPost("{id}/execute")]
    public async Task<ActionResult<ExecutionResult>> ExecutePattern(int id, [FromBody] Dictionary<string, object>? parameters = null)
    {
        var request = new PatternExecutionRequest
        {
            PatternId = id,
            Parameters = parameters ?? new Dictionary<string, object>()
        };

        var result = await _patternService.ExecutePatternAsync(request);
        
        if (!result.Success)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }

    /// <summary>
    /// Obtém o código fonte de um padrão
    /// </summary>
    [HttpGet("{id}/code")]
    public async Task<ActionResult<CodeExample>> GetPatternCode(int id)
    {
        var codeExample = await _patternService.GetPatternCodeAsync(id);
        
        if (string.IsNullOrEmpty(codeExample.Code))
        {
            return NotFound($"Código do padrão com ID {id} não encontrado");
        }

        return Ok(codeExample);
    }

    /// <summary>
    /// Obtém todas as categorias disponíveis
    /// </summary>
    [HttpGet("categories")]
    public async Task<ActionResult<IEnumerable<string>>> GetCategories()
    {
        var categories = await _patternService.GetPatternCategoriesAsync();
        return Ok(categories);
    }
}
