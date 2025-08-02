namespace GoFPatterns.Models;

public class ExecutionResult
{
    public bool Success { get; set; }
    public string Output { get; set; } = string.Empty;
    public string ErrorMessage { get; set; } = string.Empty;
    public DateTime ExecutedAt { get; set; } = DateTime.UtcNow;
    public TimeSpan ExecutionTime { get; set; }
    public Dictionary<string, object> Data { get; set; } = new();
}

public class PatternExecutionRequest
{
    public int PatternId { get; set; }
    public Dictionary<string, object> Parameters { get; set; } = new();
}

public class CodeExample
{
    public string Language { get; set; } = "csharp";
    public string Code { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public List<string> HighlightLines { get; set; } = new();
}
