using PRCopilot.API.Models;

namespace PRCopilot.API.Services;

public class OnboardingService(NvidiaLlmService llm, GitHubService github, SafetyGuardService safety)
{
    public async Task<AnalysisResponse> AnalyzeAsync(AnalysisRequest request)
    {
        string? issueContext = null;
        string? readmeContext = null;

        if (!string.IsNullOrWhiteSpace(request.RepoUrl))
        {
            if (request.IssueNumber.HasValue)
                issueContext = await github.GetIssueContextAsync(request.RepoUrl, request.IssueNumber.Value);
            readmeContext = await github.GetReadmeAsync(request.RepoUrl)
                            ?? await github.GetRepoInfoAsync(request.RepoUrl);
        }

        var githubContext = string.Join("\n\n",
            new[] { issueContext, readmeContext }.Where(s => s is not null));

        var prompt = $"""
            You are helping a first-time contributor to an open-source project get started.

            Context about the contribution they want to make:
            {request.Text}

            Generate a friendly, step-by-step onboarding guide:
            1. Explain what the project does in 2-3 sentences (use the README if available)
            2. Explain what THIS issue/task involves in plain language
            3. List the steps to set up the development environment
            4. Explain the specific change they need to make
            5. Tell them how to test their change
            6. Walk them through submitting their first PR
            7. End with encouragement and where to ask questions

            Tone: friendly, clear, patient. Assume the reader knows basic programming but
            is new to open-source contribution. Use short sentences and code snippets where helpful.
            """;

        var llmText = await llm.CompleteAsync(prompt, githubContext.Length > 0 ? githubContext : null);
        return safety.Validate(llm.ParseResponse(llmText));
    }
}
