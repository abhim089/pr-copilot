using Microsoft.AspNetCore.Mvc;
using PRCopilot.API.Models;
using PRCopilot.API.Services;

namespace PRCopilot.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TriageController(TriageService service) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<AnalysisResponse>> Post([FromBody] AnalysisRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Text)) return BadRequest("Text is required.");
        return Ok(await service.AnalyzeAsync(request));
    }
}

[ApiController]
[Route("api/[controller]")]
public class BugController(BugService service) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<AnalysisResponse>> Post([FromBody] AnalysisRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Text)) return BadRequest("Text is required.");
        return Ok(await service.AnalyzeAsync(request));
    }
}

[ApiController]
[Route("api/[controller]")]
public class CodebaseController(CodebaseService service) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<AnalysisResponse>> Post([FromBody] AnalysisRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Text)) return BadRequest("Text is required.");
        return Ok(await service.AnalyzeAsync(request));
    }
}

[ApiController]
[Route("api/[controller]")]
public class PrController(PrReviewService service) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<AnalysisResponse>> Post([FromBody] AnalysisRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Text)) return BadRequest("Text is required.");
        return Ok(await service.AnalyzeAsync(request));
    }
}

[ApiController]
[Route("api/[controller]")]
public class ContributorController(ContributorService service) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<AnalysisResponse>> Post([FromBody] AnalysisRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Text)) return BadRequest("Text is required.");
        return Ok(await service.AnalyzeAsync(request));
    }
}

[ApiController]
[Route("api/release-notes")]
public class ReleaseNotesController(ReleaseNotesService service) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<AnalysisResponse>> Post([FromBody] AnalysisRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.RepoUrl) && string.IsNullOrWhiteSpace(request.Text))
            return BadRequest("Either repoUrl or text (PR list) is required.");
        return Ok(await service.AnalyzeAsync(request));
    }
}

[ApiController]
[Route("api/[controller]")]
public class OnboardingController(OnboardingService service) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<AnalysisResponse>> Post([FromBody] AnalysisRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Text)) return BadRequest("Text is required.");
        return Ok(await service.AnalyzeAsync(request));
    }
}
