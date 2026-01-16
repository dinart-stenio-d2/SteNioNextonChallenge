using Healthcare.Claims.Processor.Application.Interfaces;
using Healthcare.Claims.Processor.Application.Models;
using Healthcare.Claims.Processor.Domain.Entities;
using Healthcare.Claims.Processor.UnitTests.Builders;
using Healthcare.Claims.Processor.UnitTests.Fakers;
using Healthcare.Claims.Processor.UnitTests.TestDoubles;
using Xunit;

namespace Healthcare.Claims.Processor.UnitTests;

public sealed class ClaimsValidationServiceTests
{
    private readonly IClaimsValidationService _service;

    public ClaimsValidationServiceTests()
    {
        var repo = new InMemoryGenericRepository<Claim>();
        var mapper = MapsterTestMapperFactory.CreateMapper();

        _service = ClaimsValidationServiceBuilder.Create(repo, mapper);
    }

    [Fact]
    public async Task ValidateAsync_ShouldReturnCorrectSummary_ForMixedValidAndInvalidClaims()
    {
        // Arrange
        // 2 valid approved
        var approvedValid1 = new ApiClaimModelFaker()
            .WithStatus("Approved")
            .Generate();

        var approvedValid2 = new ApiClaimModelFaker()
            .WithStatus("Approved")
            .Generate();

        // 1 valid but Pending (not included in totalApprovedAmount)
        var pendingValid = new ApiClaimModelFaker()
            .WithStatus("Pending")
            .Generate();

        // 2 invalid (invalid amount + invalid diagnosis)
        var invalidAmount = new ApiClaimModelFaker()
            .WithInvalidAmount()
            .WithStatus("Approved")
            .Generate();

        var invalidDiagnosis = new ApiClaimModelFaker()
            .WithInvalidDiagnosisCode()
            .WithStatus("Approved")
            .Generate();

        var claims = new List<ApiClaimModel>
        {
            approvedValid1,
            approvedValid2,
            pendingValid,
            invalidAmount,
            invalidDiagnosis
        };

        // Act
        var summary = await _service.ValidateAsync(claims, CancellationToken.None);

        // Assert
        Assert.Equal(5, summary.TotalClaims);

        // Valid: 3 (2 approved + 1 pending)
        Assert.Equal(3, summary.ValidClaims);

        // Invalid: 2
        Assert.Equal(2, summary.InvalidClaims);

        // totalApprovedAmount: sum of only valid+approved
        var expectedApprovedTotal = approvedValid1.Amount + approvedValid2.Amount;
        Assert.Equal(expectedApprovedTotal, summary.TotalApprovedAmount);
    }

    [Fact]
    public async Task ValidateAsync_WhenAllClaimsAreInvalid_ShouldReturnZeroApprovedAmount()
    {
        // Arrange
        var claims = new List<ApiClaimModel>
        {
            new ApiClaimModelFaker().WithInvalidAmount().WithStatus("Approved").Generate(),
            new ApiClaimModelFaker().WithInvalidDiagnosisCode().WithStatus("Approved").Generate(),
            new ApiClaimModelFaker().WithInvalidDiagnosisCode().WithStatus("Rejected").Generate(),
        };

        // Act
        var summary = await _service.ValidateAsync(claims, CancellationToken.None);

        // Assert
        Assert.Equal(3, summary.TotalClaims);
        Assert.Equal(0, summary.ValidClaims);
        Assert.Equal(3, summary.InvalidClaims);
        Assert.Equal(0m, summary.TotalApprovedAmount);
    }

    [Fact]
    public async Task ValidateAsync_StatusIsCaseInsensitive_ShouldMapAndCountApprovedCorrectly()
    {
        // Arrange
        var approvedLower = new ApiClaimModelFaker().WithStatus("approved").Generate();
        var approvedUpper = new ApiClaimModelFaker().WithStatus("APPROVED").Generate();

        var claims = new List<ApiClaimModel> { approvedLower, approvedUpper };

        // Act
        var summary = await _service.ValidateAsync(claims, CancellationToken.None);

        // Assert
        Assert.Equal(2, summary.TotalClaims);
        Assert.Equal(2, summary.ValidClaims);
        Assert.Equal(0, summary.InvalidClaims);
        Assert.Equal(approvedLower.Amount + approvedUpper.Amount, summary.TotalApprovedAmount);
    }

    [Fact]
    public async Task ValidateAsync_WhenStatusIsInvalid_ShouldDefaultToPending_AndNotCountAsApprovedAmount()
    {
        // Arrange
        var repo = new InMemoryGenericRepository<Claim>();
        var mapper = MapsterTestMapperFactory.CreateMapper();
        var service = ClaimsValidationServiceBuilder.Create(repo, mapper);

        var claim = new ApiClaimModelFaker()
            .WithStatus("INVALID_STATUS") // should become Pending
            .Generate();

        var claims = new List<ApiClaimModel> { claim };

        // Act
        var summary = await service.ValidateAsync(claims, CancellationToken.None);

        // Assert
        Assert.Equal(1, summary.TotalClaims);
        Assert.Equal(1, summary.ValidClaims);
        Assert.Equal(0, summary.InvalidClaims);

        //It should not be added to TotalApprovedAmount because it has become Pending.
        Assert.Equal(0m, summary.TotalApprovedAmount);
    }

    [Fact]
    public async Task ValidateAsync_ShouldClearRepositoryBeforePersistingNewBatch()
    {
        // Arrange
        var repo = new InMemoryGenericRepository<Claim>();
        var mapper = MapsterTestMapperFactory.CreateMapper();
        var service = ClaimsValidationServiceBuilder.Create(repo, mapper);

        // Pre-populates the repository with "garbage" (simulating a previous execution)
        await repo.AddRangeAsync(new List<Claim>
        {
            new Claim(1, "Old Provider", 10m, "A01", ClaimStatus.Approved),
            new Claim(2, "Old Provider", 20m, "B12", ClaimStatus.Approved)
        }, CancellationToken.None);

        Assert.Equal(2, repo.Count);

        var newBatchClaims = new List<ApiClaimModel>
        {
            new ApiClaimModelFaker().WithStatus("Approved").Generate()
        };

        // Act
        await service.ValidateAsync(newBatchClaims, CancellationToken.None);

        // Assert
        //If the service cleaned up previously, the repository should only contain the current batch file.
        Assert.Equal(1, repo.Count);
    }
}
