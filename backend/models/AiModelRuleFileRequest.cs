/// <summary>
/// Payload to create or update a rule file. FileId and ModelId come from the route.
/// </summary>
public class AiModelRuleFileRequest {
    public required string Path { get; set; }
    public required string Classification { get; set; }
    public string Category { get; set; } = string.Empty;
    public required string Purpose { get; set; }
}
