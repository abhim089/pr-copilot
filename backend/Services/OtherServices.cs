using PRCopilot.API.Models;

namespace PRCopilot.API.Services;

/// <summary>GEMINI.md Responsibility #3: Codebase Grounding.</summary>
public class CodebaseService(NvidiaLlmService llm, GitHubService github, SafetyGuardService safety)
{
    public async Task<AnalysisResponse> AnalyzeAsync(AnalysisRequest request)
    {
        // Enrich with README for repo structure context
        string? githubContext = null;
        if (!string.IsNullOrWhiteSpace(request.RepoUrl))
            githubContext = await github.GetReadmeAsync(request.RepoUrl);

        var fileTreeSection = !string.IsNullOrWhiteSpace(request.FileTree)
            ? $"\nFile tree:\n{request.FileTree}" : "";

        var prompt = $"""
            Map the following issue or feature request to relevant files and modules
            in the codebase.

            Issue/request:
            {request.Text}
            {fileTreeSection}

            Tasks:
            1. Identify which area of the codebase (frontend, backend, config, tests, docs) is affected.
            2. List specific files or directories likely involved, using paths from the file tree if provided.
            3. Suggest where the fix or implementation should go.

            IMPORTANT: Only reference files that appear in the file tree or README.
            Never invent file paths. If you cannot determine the location, say so explicitly.
            """;

        var llmText = await llm.CompleteAsync(prompt, githubContext);
        return safety.Validate(llm.ParseResponse(llmText));
    }
}

/// <summary>GEMINI.md Responsibility #4: PR Review.</summary>
public class PrReviewService(NvidiaLlmService llm, GitHubService github, SafetyGuardService safety)
{
    public async Task<AnalysisResponse> AnalyzeAsync(AnalysisRequest request)
    {
        string? githubContext = null;
        if (!string.IsNullOrWhiteSpace(request.RepoUrl) && request.PrNumber.HasValue)
            githubContext = await github.GetPrContextAsync(request.RepoUrl, request.PrNumber.Value);

        var prompt = $"""
            Review the following pull request for an open-source project.

            PR description:
            {request.Text}

            Evaluate:
            1. Does this PR clearly reference and address a specific issue?
            2. Are there edge cases or scenarios not handled?
            3. Are there risks: breaking changes, security concerns, performance issues?
            4. Are tests mentioned or included?
            5. Is the PR scope focused, or does it do too much?

            Provide SPECIFIC, ACTIONABLE feedback — not generic comments like "looks good".
            If something is missing, say exactly what is missing and why it matters.
            """;

        var llmText = await llm.CompleteAsync(prompt, githubContext);
        return safety.Validate(llm.ParseResponse(llmText));
    }
}

/// <summary>GEMINI.md Responsibility #5: Contributor Guidance.</summary>
public class ContributorService(NvidiaLlmService llm, GitHubService github, SafetyGuardService safety)
{
    public async Task<AnalysisResponse> AnalyzeAsync(AnalysisRequest request)
    {
        // Fetch README for repo structure context
        string? githubContext = null;
        if (!string.IsNullOrWhiteSpace(request.RepoUrl))
            githubContext = await github.GetReadmeAsync(request.RepoUrl)
                            ?? await github.GetRepoInfoAsync(request.RepoUrl);

        var prompt = $"""
            Generate a contributor guide for the following context.

            Context / issue / README:
            {request.Text}

            Tasks:
            1. Explain the relevant part of the project in plain language suitable for a newcomer.
            2. Provide numbered steps to contribute (fork → branch → change → test → PR).
            3. Tailor the language and complexity to a beginner if the issue seems simple.
            4. Mention any setup steps visible in the README.
            5. Recommend the contributor ask questions if anything is unclear.
            """;

        var llmText = await llm.CompleteAsync(prompt, githubContext);
        return safety.Validate(llm.ParseResponse(llmText));
    }
}
