using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace PRCopilot.API.Services;

/// <summary>
/// GitHub REST API v3 client.
/// Reads issues, PRs, READMEs, and merged PR lists from public (and private) repos.
/// GITHUB_TOKEN is optional — without it, rate limit is 60 req/hr per IP.
/// </summary>
public class GitHubService
{
    private readonly HttpClient _http;

    public GitHubService(IHttpClientFactory httpClientFactory, IConfiguration config)
    {
        _http = httpClientFactory.CreateClient("github");
        _http.BaseAddress = new Uri("https://api.github.com");
        _http.DefaultRequestHeaders.Add("User-Agent", "PRCopilot/2.0");
        _http.DefaultRequestHeaders.Add("Accept", "application/vnd.github+json");
        _http.DefaultRequestHeaders.Add("X-GitHub-Api-Version", "2022-11-28");

        var token = config["GITHUB_TOKEN"];
        if (!string.IsNullOrWhiteSpace(token))
            _http.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
    }

    /// <summary>Parses "github.com/owner/repo" or full URL into (owner, repo).</summary>
    public static (string owner, string repo) ParseRepoUrl(string repoUrl)
    {
        var clean = repoUrl
            .Replace("https://github.com/", "")
            .Replace("http://github.com/", "")
            .Replace("github.com/", "")
            .TrimEnd('/');

        var parts = clean.Split('/');
        if (parts.Length < 2)
            throw new ArgumentException($"Cannot parse repo URL: {repoUrl}");
        return (parts[0], parts[1].Split('.')[0]); // strip .git if present
    }

    /// <summary>Fetches issue title, body, and labels as a context string.</summary>
    public async Task<string?> GetIssueContextAsync(string repoUrl, int issueNumber)
    {
        try
        {
            var (owner, repo) = ParseRepoUrl(repoUrl);
            var issue = await _http.GetFromJsonAsync<GhIssue>(
                $"/repos/{owner}/{repo}/issues/{issueNumber}");
            if (issue is null) return null;

            var labels = issue.Labels?.Select(l => l.Name).ToList() ?? [];
            return $"""
                Issue #{issueNumber}: {issue.Title}
                Labels: {string.Join(", ", labels)}
                Author: {issue.User?.Login}
                State: {issue.State}

                {issue.Body ?? "(no description)"}
                """;
        }
        catch (Exception ex)
        {
            return $"(Could not fetch issue: {ex.Message})";
        }
    }

    /// <summary>Fetches PR title, body, and changed files as a context string.</summary>
    public async Task<string?> GetPrContextAsync(string repoUrl, int prNumber)
    {
        try
        {
            var (owner, repo) = ParseRepoUrl(repoUrl);
            var pr = await _http.GetFromJsonAsync<GhPr>(
                $"/repos/{owner}/{repo}/pulls/{prNumber}");
            if (pr is null) return null;

            var files = await _http.GetFromJsonAsync<List<GhFile>>(
                $"/repos/{owner}/{repo}/pulls/{prNumber}/files");
            var fileList = string.Join("\n", files?.Take(15)
                .Select(f => $"  • {f.Filename} (+{f.Additions}/-{f.Deletions} lines)") ?? []);

            return $"""
                PR #{prNumber}: {pr.Title}
                State: {pr.State} | Merged: {(pr.MergedAt.HasValue ? pr.MergedAt.Value.ToString("yyyy-MM-dd") : "no")}
                Author: {pr.User?.Login}

                {pr.Body ?? "(no description)"}

                Changed files:
                {fileList}
                """;
        }
        catch (Exception ex)
        {
            return $"(Could not fetch PR: {ex.Message})";
        }
    }

    /// <summary>Fetches repo README (truncated to 3000 chars to fit in context).</summary>
    public async Task<string?> GetReadmeAsync(string repoUrl)
    {
        try
        {
            var (owner, repo) = ParseRepoUrl(repoUrl);
            var content = await _http.GetFromJsonAsync<GhContent>(
                $"/repos/{owner}/{repo}/readme");
            if (content?.Content is null) return null;

            var bytes = Convert.FromBase64String(content.Content.Replace("\n", ""));
            var text = System.Text.Encoding.UTF8.GetString(bytes);
            return text.Length > 3000 ? text[..3000] + "\n...(truncated)" : text;
        }
        catch { return null; }
    }

    /// <summary>Lists merged PR titles since the given date — used for release notes.</summary>
    public async Task<List<string>> GetMergedPrTitlesAsync(string repoUrl, DateTime since)
    {
        try
        {
            var (owner, repo) = ParseRepoUrl(repoUrl);
            var prs = await _http.GetFromJsonAsync<List<GhPr>>(
                $"/repos/{owner}/{repo}/pulls?state=closed&sort=updated&direction=desc&per_page=50");

            return prs?
                .Where(p => p.MergedAt.HasValue && p.MergedAt.Value >= since)
                .Select(p => p.Title)
                .ToList() ?? [];
        }
        catch { return []; }
    }

    /// <summary>Fetches repo description and topics for context.</summary>
    public async Task<string?> GetRepoInfoAsync(string repoUrl)
    {
        try
        {
            var (owner, repo) = ParseRepoUrl(repoUrl);
            var info = await _http.GetFromJsonAsync<GhRepo>($"/repos/{owner}/{repo}");
            if (info is null) return null;
            return $"Repo: {info.FullName}\nDescription: {info.Description}\nLanguage: {info.Language}\nStars: {info.StargazersCount}";
        }
        catch { return null; }
    }
}

// GitHub API DTOs
record GhIssue(
    [property: JsonPropertyName("title")] string Title,
    [property: JsonPropertyName("body")] string? Body,
    [property: JsonPropertyName("state")] string? State,
    [property: JsonPropertyName("user")] GhUser? User,
    [property: JsonPropertyName("labels")] List<GhLabel>? Labels
);
record GhPr(
    [property: JsonPropertyName("title")] string Title,
    [property: JsonPropertyName("body")] string? Body,
    [property: JsonPropertyName("state")] string? State,
    [property: JsonPropertyName("merged_at")] DateTime? MergedAt,
    [property: JsonPropertyName("user")] GhUser? User
);
record GhFile(
    [property: JsonPropertyName("filename")] string Filename,
    [property: JsonPropertyName("additions")] int Additions,
    [property: JsonPropertyName("deletions")] int Deletions
);
record GhContent(
    [property: JsonPropertyName("content")] string? Content
);
record GhRepo(
    [property: JsonPropertyName("full_name")] string FullName,
    [property: JsonPropertyName("description")] string? Description,
    [property: JsonPropertyName("language")] string? Language,
    [property: JsonPropertyName("stargazers_count")] int StargazersCount
);
record GhUser([property: JsonPropertyName("login")] string Login);
record GhLabel([property: JsonPropertyName("name")] string Name);
