using Miniblog.Core.Models;

namespace Miniblog.Core.Services;

public interface IContentProcessingService
{
    public Task<ContentProcessingResult> ProcessContentAsync(string content);
    public Task<PiiDetectionResult> DetectPiiAsync(string content);
}
