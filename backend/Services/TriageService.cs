using PRCopilot.API.Models;

namespace PRCopilot.API.Services;

/// <summary>
/// GEMINI.md Responsibility #1: Issue Triage.
/// Powered by NVIDIA Nemotron-Super — classifies type, priority, labels,
/// detects duplicates, and surfaces structured triage metadata.
/// </summary>
public class TriageService(NvidiaLlmService llm, GitHubService github, SafetyGuardService safety)
{
    public async Task<AnalysisResponse> AnalyzeAsync(AnalysisRequest request)
    {
        // Enrich with GitHub context if issue number provided
        string? githubContext = null;
        if (!string.IsNullOrWhiteSpace(request.RepoUrl) && request.IssueNumber.HasValue)
            githubContext = await github.GetIssueContextAsync(request.RepoUrl, request.IssueNumber.Value);

        var prompt = $"""
            Triage the following GitHub issue for an open-source project.

            Issue text:
            {request.Text}

            Tasks:
            1. Classify the issue type: bug | feature | question | documentation | enhancement
            2. Assign priority: low | medium | high | critical
            3. Suggest 2–4 appropriate GitHub labels
            4. Note if this appears to be a duplicate (look for issue references like #123)
            5. Identify any referenced issue numbers

            In your Summary, start with a line in this exact format:
            Type: <type> | Priority: <priority> | Labels: <label1>, <label2>
            """;

        var llmText = await llm.CompleteAsync(prompt, githubContext);
        var response = llm.ParseResponse(llmText, ExtractTriageMeta(llmText));
        return safety.Validate(response);
    }

    private static TriageResult ExtractTriageMeta(string text)
    {
        // Parse the "Type: bug | Priority: high | Labels: auth, backend" line
        var line = text.Split('\n')
            .FirstOrDefault(l => l.Contains("Type:") && l.Contains("Priority:")) ?? "";

        var type = Extract(line, "Type:") is var t && IsValidType(t) ? t : "enhancement";
        var priority = Extract(line, "Priority:") is var p && IsValidPriority(p) ? p : "low";
        var labels = Extract(line, "Labels:")
            .Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
            .Take(5).ToList();

        var isDuplicate = text.Contains("duplicate", StringComparison.OrdinalIgnoreCase);
        var relatedIssues = ExtractIssueRefs(text);

        return new TriageResult(type, priority, labels, isDuplicate, relatedIssues);
    }

    private static string Extract(string line, string key)
    {
        var idx = line.IndexOf(key, StringComparison.OrdinalIgnoreCase);
        if (idx < 0) return string.Empty;
        var after = line[(idx + key.Length)..].Trim();
        var end = after.IndexOf('|');
        return (end > 0 ? after[..end] : after).Trim().ToLower();
    }

    private static bool IsValidType(string t) =>
        t is "bug" or "feature" or "question" or "documentation" or "enhancement";
    private static bool IsValidPriority(string p) =>
        p is "low" or "medium" or "high" or "critical";

    private static List<string> ExtractIssueRefs(string text) =>
        text.Split(' ')
            .Where(w => w.StartsWith('#') && int.TryParse(w.TrimStart('#').TrimEnd(',', '.', ')'), out _))
            .Take(5).ToList();
}
