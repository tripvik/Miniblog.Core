namespace Miniblog.Core.Models;

public class PiiDetectionResult
{
    public bool ContainsPii { get; set; }
    public List<PiiItem> DetectedPii { get; set; } = new();
    public string CleanedContent { get; set; } = string.Empty;
}

public class PiiItem
{
    public string Type { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}
