namespace PromptBuilder.Models;

public class PromptResponse
{
    public string TextFormat { get; set; } = string.Empty;
    public string MarkdownFormat { get; set; } = string.Empty;
    public bool Success { get; set; }
    public string? ErrorMessage { get; set; }
}
