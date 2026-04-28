using System.Net.Http.Json;
using System.Text.Json.Serialization;
using PRCopilot.API.Models;

namespace PRCopilot.API.Services;

/// <summary>
/// Calls NVIDIA Nemotron-3-Super via the OpenAI-compatible NIM API.
/// Model: nvidia/nemotron-3-super-120b-a12b
/// Endpoint: https://integrate.api.nvidia.com/v1/chat/completions
///
/// NVIDIA highlights this model for coding, planning, tool calling,
/// and collaborative-agent workloads — a natural fit for GitHub triage.
/// </summary>
public class NvidiaLlmService
{
    private readonly HttpClient _http;
    private const string Model = "nvidia/nemotron-3-super-120b-a12b";

    private const string SystemPrompt = """
        You are an AI Maintainer Copilot helping nonprofits, student groups,
        civic-tech teams, and small open-source projects manage their GitHub repositories.

        Your responsibilities:
        1. Issue Triage — classify type, priority, labels, detect duplicates
        2. Bug Reproduction — extract steps, expected/actual behavior, root cause
        3. Codebase Grounding — map issues to relevant files and modules
        4. PR Review — evaluate completeness, risks, edge cases
        5. Contributor Guidance — onboard newcomers step-by-step
        6. Release Notes — draft changelogs from merged PRs
        7. Safety — never invent APIs/files that don't exist; say "I am not sure" when uncertain

        ALWAYS respond in EXACTLY this format:
        ### Summary
        (1–3 sentences)

        ### Analysis
        (detailed step-by-step reasoning)

        ### Recommendations
        (numbered actionable steps)

        ### Confidence
        high/medium/low — reason

        Be concise, precise, and actionable. Never guess blindly.
        """;

    public NvidiaLlmService(IHttpClientFactory httpClientFactory, IConfiguration config)
    {
        _http = httpClientFactory.CreateClient("nvidia");
        var apiKey = config["NVIDIA_API_KEY"] ?? throw new InvalidOperationException(
            "NVIDIA_API_KEY not set. Add it to your .env file.");
        _http.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", apiKey);
        _http.BaseAddress = new Uri("https://integrate.api.nvidia.com");
    }

    /// <summary>
    /// Sends a prompt to Nemotron-Super and returns the raw completion text.
    /// </summary>
    public async Task<string> CompleteAsync(string userPrompt, string? githubContext = null)
    {
        var messages = new List<object>
        {
            new { role = "system", content = SystemPrompt }
        };

        if (!string.IsNullOrWhiteSpace(githubContext))
            messages.Add(new { role = "user", content = $"GitHub Context:\n---\n{githubContext}\n---" });

        messages.Add(new { role = "user", content = userPrompt });

        var body = new
        {
            model = Model,
            messages,
            temperature = 0.3,
            top_p = 0.9,
            max_tokens = 1024,
            stream = false
        };

        var response = await _http.PostAsJsonAsync("/v1/chat/completions", body);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<NvidiaCompletionResponse>();
        return result?.Choices?.FirstOrDefault()?.Message?.Content
               ?? "No response received from NVIDIA Nemotron-Super.";
    }

    /// <summary>
    /// Parses the LLM's structured response into an AnalysisResponse.
    /// </summary>
    public AnalysisResponse ParseResponse(string llmText, object? metadata = null)
    {
        var summary = ExtractSection(llmText, "Summary");
        var analysis = ExtractSection(llmText, "Analysis");
        var recommendations = ExtractSection(llmText, "Recommendations");
        var confidenceRaw = ExtractSection(llmText, "Confidence").Trim();

        var confidence = confidenceRaw.StartsWith("high", StringComparison.OrdinalIgnoreCase) ? "high"
            : confidenceRaw.StartsWith("medium", StringComparison.OrdinalIgnoreCase) ? "medium"
            : "low";

        return new AnalysisResponse(
            summary.Length > 0 ? summary : llmText[..Math.Min(200, llmText.Length)],
            analysis,
            recommendations,
            confidence,
            confidenceRaw.Length > 8 ? confidenceRaw : "Based on AI analysis.",
            metadata
        );
    }

    private static string ExtractSection(string text, string section)
    {
        var marker = $"### {section}";
        var start = text.IndexOf(marker, StringComparison.OrdinalIgnoreCase);
        if (start < 0) return string.Empty;

        start = text.IndexOf('\n', start) + 1;
        var nextSection = text.IndexOf("### ", start, StringComparison.OrdinalIgnoreCase);
        var end = nextSection > start ? nextSection : text.Length;

        return text[start..end].Trim();
    }
}

// NVIDIA API response DTOs
record NvidiaCompletionResponse(
    [property: JsonPropertyName("choices")] List<NvidiaChoice>? Choices
);
record NvidiaChoice(
    [property: JsonPropertyName("message")] NvidiaMessage? Message
);
record NvidiaMessage(
    [property: JsonPropertyName("content")] string? Content
);
