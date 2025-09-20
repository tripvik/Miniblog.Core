namespace Miniblog.Core.Models;

public class ContentProcessingResult
{
    public string ProcessedContent { get; set; } = string.Empty;
    public PiiDetectionResult PiiResult { get; set; } = new();
    public bool IsReadyForPublishing => !PiiResult.ContainsPii;
}
