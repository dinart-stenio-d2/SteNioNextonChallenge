namespace Healthcare.Claims.Processor.Application.Models
{
    public sealed class ClaimsValidationSummaryModel
    {
        public int TotalClaims { get; init; }
        public int ValidClaims { get; init; }
        public int InvalidClaims { get; init; }
        public decimal TotalApprovedAmount { get; init; }
    }
}
