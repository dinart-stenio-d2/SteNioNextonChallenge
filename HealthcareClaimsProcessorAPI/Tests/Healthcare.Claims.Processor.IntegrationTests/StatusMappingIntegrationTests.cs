using Healthcare.Claims.Processor.Application.Interfaces;
using Healthcare.Claims.Processor.IntegrationTests.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace Healthcare.Claims.Processor.IntegrationTests;

[Collection(nameof(ClaimsProcessorCollection))]
public sealed class StatusMappingIntegrationTests
{
    private readonly ClaimsProcessorFixture _fixture;

    public StatusMappingIntegrationTests(ClaimsProcessorFixture fixture)
    {
        _fixture = fixture;
    }


    [Fact]
    public async Task ValidateAsync_WhenStatusIsUnknown_ShouldDefaultToPending_AndNotSumApprovedAmount()
    {
        var provider = _fixture.CreateProviderForTest();
        using var scope = provider.CreateScope();

        var service = scope.ServiceProvider.GetRequiredService<IClaimsValidationService>();

        var claims = new List<ApiClaimModel>
            {
                new ApiClaimModel
                {
                    Id = 10,
                    Provider = "Provider X",
                    Amount = 200m,
                    DiagnosisCode = "A12",
                    Status = "SOMETHING_UNKNOWN"
                }
            };

        var summary = await service.ValidateAsync(claims, CancellationToken.None);

        Assert.Equal(1, summary.TotalClaims);
        Assert.Equal(1, summary.ValidClaims);
        Assert.Equal(0, summary.InvalidClaims);
        Assert.Equal(0m, summary.TotalApprovedAmount);
    }

}
