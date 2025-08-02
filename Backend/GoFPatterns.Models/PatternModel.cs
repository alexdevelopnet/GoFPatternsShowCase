namespace GoFPatterns.Models;

public enum PatternCategory
{
    Creational,
    Structural,
    Behavioral
}

public class PatternModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string BiblicalTheme { get; set; } = string.Empty;
    public string BiblicalVerse { get; set; } = string.Empty;
    public PatternCategory Category { get; set; }
    public string Intent { get; set; } = string.Empty;
    public string Structure { get; set; } = string.Empty;
    public List<string> Participants { get; set; } = new();
    public string Implementation { get; set; } = string.Empty;
    public string Example { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
