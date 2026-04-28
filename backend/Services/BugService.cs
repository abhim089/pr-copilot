using PRCopilot.API.Models;

namespace PRCopilot.API.Services;

/// <summary>
/// GEMINI.md Responsibility #2: Bug Reproduction.
/// Powered by NVIDIA Nemotron-Super — extracts reproduction steps,
/// expected/actual behavior, root cause hypotheses.
/// Asks for clarification when info is missing — never guesses.
/// </summary>
public class BugService(NvidiaLlmService llm, GitHubService github, SafetyGuardService safety)
{
    public async Task<AnalysisResponse> AnalyzeAsync(AnalysisRequest request)
    {
        string? githubContext = null;
        if (!string.IsNullOrWhiteSpace(request.RepoUrl) && request.IssueNumber.HasValue)
            githubContext = await github.GetIssueContextAsync(request.RepoUrl, request.IssueNumber.Value);

        var prompt = $"""
            Analyze the following bug report for an open-source project.

            Bug report:
            {request.Text}

            Tasks:
            1. Extract (or note as MISSING):
               - Steps to reproduce (numbered list)
               - Expected behavior
               - Actual behavior / error message
            2. Hypothesize root cause IF clearly inferable from the text. Do not guess.
            3. If critical information is missing, list exactly what to ask the reporter.
            4. Keep your tone helpful and beginner-friendly.

            Important: If this is a vague report with missing info, focus your Recommendations
            on specific clarifying questions to ask the reporter — not on guesses about the fix.
            """;

        var llmText = await llm.CompleteAsync(prompt, githubContext);
        return safety.Validate(llm.ParseResponse(llmText));
    }
}
