namespace Healthcare.Claims.Processor.Domain.Entities
{
    // <summary>
    /// Summary produced by the domain after processing claims.
    /// </summary>
    public sealed class ClaimValidationSummary
    {
        public ClaimValidationSummary(int totalClaims, int validClaims, int invalidClaims, decimal totalApprovedAmount)
        {
            TotalClaims = totalClaims;
            ValidClaims = validClaims;
            InvalidClaims = invalidClaims;
            TotalApprovedAmount = totalApprovedAmount;
        }

        public int TotalClaims { get; }
        public int ValidClaims { get; }
        public int InvalidClaims { get; }
        public decimal TotalApprovedAmount { get; }
    }
}
