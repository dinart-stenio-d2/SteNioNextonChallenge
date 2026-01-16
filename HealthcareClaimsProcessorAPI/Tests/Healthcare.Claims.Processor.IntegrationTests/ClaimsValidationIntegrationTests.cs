using Bogus;
using Healthcare.Claims.Processor.Application.Interfaces;
using Healthcare.Claims.Processor.Application.Models;
using Healthcare.Claims.Processor.IntegrationTests.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Healthcare.Claims.Processor.IntegrationTests;

public sealed class ClaimsValidationIntegrationTests : IClassFixture<ClaimsProcessorFixture>
{
    private readonly ClaimsProcessorFixture _fixture;

    public ClaimsValidationIntegrationTests(ClaimsProcessorFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task ValidateAsync_ShouldReturnSummary_WithApprovedAmountOnlyForValidApprovedClaims()
    {
        var provider = _fixture.CreateProviderForTest();
        using var scope = provider.CreateScope();

        var service = scope.ServiceProvider.GetRequiredService<IClaimsValidationService>();

        var claims = new List<ApiClaimModel>
    {
        new ApiClaimModel { Id = 1, Provider = "Provider A", Amount = 100m, DiagnosisCode = "A01", Status = "Approved" },
        new ApiClaimModel { Id = 2, Provider = "Provider B", Amount = 50m,  DiagnosisCode = "B123", Status = "Pending" },
        new ApiClaimModel { Id = 3, Provider = "Provider C", Amount = -10m, DiagnosisCode = "C01", Status = "Approved" },
        new ApiClaimModel { Id = 4, Provider = "Provider D", Amount = 20m,  DiagnosisCode = "ZZZ", Status = "Approved" }
    };

        var summary = await service.ValidateAsync(claims, CancellationToken.None);

        Assert.Equal(4, summary.TotalClaims);
        Assert.Equal(2, summary.ValidClaims);
        Assert.Equal(2, summary.InvalidClaims);
        Assert.Equal(100m, summary.TotalApprovedAmount);
    }
}

