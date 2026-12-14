public class AiModelRuleFile {
    public required string FileId { get; set; }
    public required string ModelId { get; set; }
    public required string Path { get; set; }
    public required string Classification { get; set; }
    public required string Category { get; set; }
    public required string Purpose { get; set; }
    public DateTime? CreatedOn { get; set; }
    public DateTime? UpdatedOn { get; set; }
}