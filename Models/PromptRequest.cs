namespace PromptBuilder.Models;

public class PromptRequest
{
    public string ExcelPurpose { get; set; } = string.Empty;
    public DataFeedingType DataFeeding { get; set; }
    public string? ManualDataDescription { get; set; }
    public IFormFile? ExcelFile { get; set; }
    public string? FileExtract { get; set; }
    public ConfidentialityLevel Confidentiality { get; set; }
    public ResultType ResultType { get; set; }
    public string ResultDescription { get; set; } = string.Empty;
}

public enum DataFeedingType
{
    Manual,
    Automatic
}

public enum ConfidentialityLevel
{
    Public,
    Internal,
    Confidential,
    Restricted
}

public enum ResultType
{
    Report,
    Dashboard
}
