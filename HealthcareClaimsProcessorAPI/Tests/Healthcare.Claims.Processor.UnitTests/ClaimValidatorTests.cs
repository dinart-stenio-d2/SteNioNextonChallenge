using Bogus;
using Healthcare.Claims.Processor.Domain.Entities;
using Xunit;

namespace Healthcare.Claims.Processor.UnitTests;

public sealed class ClaimValidatorTests
{
    private readonly Faker _faker = new();

    [Fact]
    public void IsValid_WhenAmountIsPositive_AndDiagnosisCodeMatchesPattern_ShouldBeTrue()
    {
        // Arrange
        var claim = new Claim(
            id: _faker.Random.Int(1, 100_000),
            provider: _faker.Company.CompanyName(),
            amount: _faker.Random.Decimal(0.01m, 5000m),
            diagnosisCode: "A01",
            status: ClaimStatus.Pending);

        // Act
        var isValid = claim.IsValid();

        // Assert
        Assert.True(isValid);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-0.01)]
    [InlineData(-10)]
    public void IsValid_WhenAmountIsNotGreaterThanZero_ShouldBeFalse(decimal amount)
    {
        // Arrange
        var claim = new Claim(
            id: _faker.Random.Int(1, 100_000),
            provider: _faker.Company.CompanyName(),
            amount: amount,
            diagnosisCode: "A01",
            status: ClaimStatus.Pending);

        // Act
        var isValid = claim.IsValid();

        // Assert
        Assert.False(isValid);
    }

    [Theory]
    [InlineData("AA01")] // 2 letters
    [InlineData("A0")] // 1 digit
    [InlineData("A01234")] // 5 digits
    [InlineData("1A01")] // starts with a digit
    [InlineData("")] // empty
    public void IsValid_WhenDiagnosisCodeDoesNotMatchPattern_ShouldBeFalse(string diagnosisCode)
    {
        // Arrange
        var claim = new Claim(
            id: _faker.Random.Int(1, 100_000),
            provider: _faker.Company.CompanyName(),
            amount: _faker.Random.Decimal(0.01m, 5000m),
            diagnosisCode: diagnosisCode,
            status: ClaimStatus.Pending);

        // Act
        var isValid = claim.IsValid();

        // Assert
        Assert.False(isValid);
    }

    [Theory]
    [InlineData("A01")] // 2 digits 
    [InlineData("B99")] // 2 digits 
    [InlineData("C0001")] // 4 digits 
    [InlineData("Z9999")] // 4 digits
    public void IsValid_WhenDiagnosisCodeHas2To4Digits_ShouldBeTrue(string diagnosisCode)
    {
        // Arrange
        var claim = new Claim(
            id: _faker.Random.Int(1, 100_000),
            provider: _faker.Company.CompanyName(),
            amount: _faker.Random.Decimal(0.01m, 5000m),
            diagnosisCode: diagnosisCode,
            status: ClaimStatus.Pending);

        // Act
        var isValid = claim.IsValid();

        // Assert
        Assert.True(isValid);
    }

    [Theory]

    [InlineData("A1")] // 1 digit
    [InlineData("A12345")] // 5 digits
    [InlineData("AA12")] // 2 letters
    [InlineData("1A12")] // starts with a number
    [InlineData("A12B")] // ends with a letter
    public void IsValid_WhenDiagnosisCodeIsOutsideLimits_ShouldBeFalse(string diagnosisCode)
    {
        // Arrange
        var claim = new Claim(
            id: _faker.Random.Int(1, 100_000),
            provider: _faker.Company.CompanyName(),
            amount: _faker.Random.Decimal(0.01m, 5000m),
            diagnosisCode: diagnosisCode,
            status: ClaimStatus.Pending);

        // Act
        var isValid = claim.IsValid();

        // Assert
        Assert.False(isValid);
    }
}

