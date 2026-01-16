using Healthcare.Claims.Processor.Application.Models;

namespace Healthcare.Claims.Processor.Application.Interfaces
{
    public interface IClaimsValidationService
    {
        Task<ClaimsValidationSummaryModel> ValidateAsync(IReadOnlyCollection<ApiClaimModel> claims, CancellationToken cancellationToken);
    }
}
