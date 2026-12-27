namespace LagerGate.Core;

public enum ImportJobStatus
{
    Succeeded,
    Partial,
    Failed,
    DuplicateIgnored
}

public class ImportJob
{
    public int Id { get; set; }
    public string SourceName { get; set; } = string.Empty;
    public string PayloadHash { get; set; } = string.Empty;
    public ImportJobStatus Status { get; set; }
    public int ErrorCount { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public List<ImportJobError> Errors { get; set; } = [];
}

public class ImportJobError
{
    public int Id { get; set; }
    public int ImportJobId { get; set; }
    public ImportJob ImportJob { get; set; } = null!;
    public int LineNumber { get; set; }
    public string ErrorCode { get; set; } = string.Empty;
    public string RawLine { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}
