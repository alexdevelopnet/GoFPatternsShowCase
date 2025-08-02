using GoFPatterns.Models;

namespace GoFPatterns.Core.Interfaces;

public interface IPatternService
{
    Task<IEnumerable<PatternModel>> GetAllPatternsAsync();
    Task<IEnumerable<PatternModel>> GetPatternsByCategoryAsync(PatternCategory category);
    Task<PatternModel?> GetPatternByIdAsync(int id);
    Task<ExecutionResult> ExecutePatternAsync(PatternExecutionRequest request);
    Task<CodeExample> GetPatternCodeAsync(int patternId);
    Task<IEnumerable<string>> GetPatternCategoriesAsync();
}
