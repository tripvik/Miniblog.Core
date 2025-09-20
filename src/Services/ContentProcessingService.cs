using Microsoft.Extensions.AI;
using Miniblog.Core.Models;
using System.Diagnostics;

namespace Miniblog.Core.Services;

public class ContentProcessingService(IChatClient chatClient) : IContentProcessingService
{
    public async Task<ContentProcessingResult> ProcessContentAsync(string content)
    {
        if (string.IsNullOrWhiteSpace(content))
        {
            return new ContentProcessingResult
            {
                ProcessedContent = content,
                PiiResult = new PiiDetectionResult { CleanedContent = content }
            };
        }

        // First detect PII
        var piiResult = await DetectPiiAsync(content);
        
        // If PII is found, return without further processing
        if (piiResult.ContainsPii)
        {
            return new ContentProcessingResult
            {
                ProcessedContent = content, // Keep original content for editing
                PiiResult = piiResult
            };
        }

        // Process content for grammar and readability improvements
        var improvedContent = await ImproveContentAsync(content);

        return new ContentProcessingResult
        {
            ProcessedContent = improvedContent,
            PiiResult = piiResult
        };
    }

    public async Task<PiiDetectionResult> DetectPiiAsync(string content)
    {
        if (string.IsNullOrWhiteSpace(content))
        {
            return new PiiDetectionResult { CleanedContent = content };
        }

        try
        {
            var prompt = $@"
Analyze the following text for personally identifiable information (PII). 
Look for: phone numbers, email addresses, postal addresses, credit card numbers, 
government IDs (SSN, passport numbers, etc.), and usernames that look like personal handles.

Return a JSON object with:
- containsPii: boolean indicating if PII was found
- detectedPii: array of objects with 'type', 'value', and 'description' properties
- cleanedContent: the original content (do not modify it, just return as-is)

Text to analyze:
{content}

Respond with only the JSON object, no other text.";

            var messages = new List<ChatMessage>
            {
                new(ChatRole.User, prompt)
            };

            var response = await chatClient.GetResponseAsync<PiiDetectionResult>(messages);

            if (!string.IsNullOrWhiteSpace(response.Text))
            {
                return response.Result;
            }

            return new PiiDetectionResult { CleanedContent = content };
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
            // If AI fails, return safe default
            return new PiiDetectionResult { CleanedContent = content };
        }
    }

    private async Task<string> ImproveContentAsync(string content)
    {
        try
        {
            var prompt = $@"
                Please improve the following blog post content by:

                1. Correcting spelling, grammar, and punctuation errors
                2. Improving sentence structure for clarity and natural flow
                3. Making it more readable and engaging (conversational tone)
                4. Adding simple formatting like headings or lists where appropriate
                5. Preserving the original meaning, context, and tone

                Do not add unrelated content or external opinions. Return only the improved content without any explanations.

                Content to improve:
                {content}";

            var messages = new List<ChatMessage>
            {
                new(ChatRole.User, prompt)
            };

            var response = await chatClient.GetResponseAsync(messages);
            
            // Use reflection to access the response text
            if (response != null)
            {
                return response.Text;
            }
            
            return content;
        }
        catch
        {
            // If AI fails, return original content
            return content;
        }
    }
}
