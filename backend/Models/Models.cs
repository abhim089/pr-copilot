namespace PRCopilot.API.Models;

public record AnalysisRequest(
    string Text,
    string? RepoUrl = null,
    string? FileTree = null,
    int? IssueNumber = null,
    int? PrNumber = null,
    string? Since = null          // ISO date string e.g. "2024-01-01" — used by release notes
);

public record AnalysisResponse(
    string Summary,
    string Analysis,
    string Recommendations,
    string Confidence,
    string ConfidenceReason,
    object? Metadata = null
);

public record TriageResult(
    string Type,
    string Priority,
    List<string> Labels,
    bool IsDuplicate,
    List<string> RelatedIssues
);
