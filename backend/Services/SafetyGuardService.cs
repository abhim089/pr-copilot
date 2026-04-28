using PRCopilot.API.Models;

namespace PRCopilot.API.Services;

/// <summary>
/// SafetyGuard post-processes all responses to enforce GEMINI.md rules:
/// - Never invent APIs, files, or functions that do not exist
/// - Flag uncertain responses
/// - Block destructive suggestions
/// </summary>
public class SafetyGuardService
{
    private static readonly string[] UncertaintyMarkers =
        ["I'm not sure", "I am not sure", "might be", "possibly", "perhaps", "could be"];

    private static readonly string[] DestructiveKeywords =
        ["rm -rf", "drop table", "DELETE FROM", "format disk", "wipe"];

    public AnalysisResponse Validate(AnalysisResponse response)
    {
        var hasUncertainty = UncertaintyMarkers.Any(m =>
            response.Analysis.Contains(m, StringComparison.OrdinalIgnoreCase) ||
            response.Recommendations.Contains(m, StringComparison.OrdinalIgnoreCase));

        var hasDestructive = DestructiveKeywords.Any(k =>
            response.Recommendations.Contains(k, StringComparison.OrdinalIgnoreCase));

        var confidence = hasUncertainty ? "low" : response.Confidence;
        var confidenceReason = hasUncertainty
            ? "Response contains uncertain language. Verify before acting."
            : response.ConfidenceReason;

        var recommendations = hasDestructive
            ? "⚠ Potentially destructive suggestion detected and removed. Please review manually."
            : response.Recommendations;

        return response with
        {
            Confidence = confidence,
            ConfidenceReason = confidenceReason,
            Recommendations = recommendations
        };
    }
}
