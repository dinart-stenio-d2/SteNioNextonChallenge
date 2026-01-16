using Healthcare.Claims.Processor.Application.Interfaces;
using Healthcare.Claims.Processor.Application.Models;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("claims")]
public sealed class ClaimsController : ControllerBase
{
    private readonly IClaimsValidationService _service;
    private readonly ILogger<ClaimsController> _logger;

    public ClaimsController(
        IClaimsValidationService service,
        ILogger<ClaimsController> logger)
    {
        _service = service;
        _logger = logger;
    }

    [HttpPost("validate")]
    [ProducesResponseType(typeof(ClaimsValidationSummaryModel), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Validate(
        [FromBody] List<ApiClaimModel> claims,
        CancellationToken cancellationToken)
    {
        try
        {
            var summary = await _service.ValidateAsync(claims, cancellationToken);
            return Ok(summary);
        }
        catch (OperationCanceledException ex) when (cancellationToken.IsCancellationRequested)
        {
            _logger.LogWarning(ex, "Request was cancelled by the client.");

            return StatusCode(StatusCodes.Status499ClientClosedRequest, new ProblemDetails
            {
                Title = "Request cancelled",
                Detail = "The request was cancelled by the client.",
                Status = StatusCodes.Status499ClientClosedRequest,
                Type = nameof(OperationCanceledException)
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error while validating claims.");

            return StatusCode(StatusCodes.Status500InternalServerError, new ProblemDetails
            {
                Title = "Internal server error",
                Detail = "An unexpected error occurred.",
                Status = StatusCodes.Status500InternalServerError,
                Type = ex.GetType().Name
            });
        }
    }
}
