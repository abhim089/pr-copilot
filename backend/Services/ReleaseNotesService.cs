using PRCopilot.API.Models;

namespace PRCopilot.API.Services;

/// <summary>
/// Drafts structured release notes from merged PRs using Nemotron-Super.
/// Groups changes into Features, Bug Fixes, and Breaking Changes.
/// </summary>
public class ReleaseNotesService(NvidiaLlmService llm, GitHubService github, SafetyGuardService safety)
{
    public async Task<AnalysisResponse> AnalyzeAsync(AnalysisRequest request)
    {
        var since = DateTime.TryParse(request.Since, out var d) ? d : DateTime.UtcNow.AddDays(-30);
        var prTitles = new List<string>();

        // Fetch merged PRs from GitHub if repo URL given
        if (!string.IsNullOrWhiteSpace(request.RepoUrl))
            prTitles = await github.GetMergedPrTitlesAsync(request.RepoUrl, since);

        // Fall back to text if provided manually
        if (prTitles.Count == 0 && !string.IsNullOrWhiteSpace(request.Text))
            prTitles = request.Text.Split('\n', StringSplitOptions.RemoveEmptyEntries).ToList();

        if (prTitles.Count == 0)
        {
            return new AnalysisResponse(
                "No merged PRs found in the specified time range.",
                "Either no PRs were merged since the given date, or a GitHub token may be needed to access this repo.",
                "1. Verify the repo URL and date range.\n2. Add a GITHUB_TOKEN to your .env for private or rate-limited repos.",
                "low",
                "No data available."
            );
        }

        var prList = string.Join("\n", prTitles.Select((t, i) => $"{i + 1}. {t}"));
        var sinceStr = since.ToString("yyyy-MM-dd");

        var prompt = $"""
            Draft release notes for an open-source project based on these merged pull requests
            since {sinceStr}:

            {prList}

            Format:
            - Group into sections: ## ✨ New Features, ## 🐛 Bug Fixes, ## ⚠️ Breaking Changes
            - Use bullet points under each section
            - Write in past tense, user-facing language
            - Skip internal/chore PRs (deps, CI, formatting) unless significant
            - If a section has no items, omit it

            In your Summary, include a one-line overview like:
            "Released X features and Y fixes since {sinceStr}."
            """;

        var llmText = await llm.CompleteAsync(prompt);
        return safety.Validate(llm.ParseResponse(llmText));
    }
}

