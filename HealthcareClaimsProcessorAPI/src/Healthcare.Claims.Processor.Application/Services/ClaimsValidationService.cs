using Healthcare.Claims.Processor.Application.Interfaces;
using Healthcare.Claims.Processor.Application.Models;
using Healthcare.Claims.Processor.Domain.Entities;
using Healthcare.Claims.Processor.Domain.Interfaces;
using MapsterMapper;
using Microsoft.Extensions.Logging;

namespace Healthcare.Claims.Processor.Application.Services;

public sealed class ClaimsValidationService : IClaimsValidationService
{
    private readonly IGenericRepository<Claim> _claimRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<ClaimsValidationService> _logger;

    public ClaimsValidationService(
        IGenericRepository<Claim> claimRepository,
        IMapper mapper,
        ILogger<ClaimsValidationService> logger)
    {
        _claimRepository = claimRepository;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<ClaimsValidationSummaryModel> ValidateAsync(
        IReadOnlyCollection<ApiClaimModel> claims,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Starting claims validation. Total received: {TotalClaims}", claims?.Count ?? 0);

        var domainClaims = _mapper.Map<List<Claim>>(claims);

        var batch = new ClaimsBatch(Guid.NewGuid());
        batch.AddClaims(domainClaims);

        var domainSummary = await batch.ProcessAsync(_claimRepository, cancellationToken);

        return new ClaimsValidationSummaryModel
        {
            TotalClaims = domainSummary.TotalClaims,
            ValidClaims = domainSummary.ValidClaims,
            InvalidClaims = domainSummary.InvalidClaims,
            TotalApprovedAmount = domainSummary.TotalApprovedAmount
        };
    }
}
