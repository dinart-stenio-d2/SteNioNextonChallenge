namespace Healthcare.Claims.Processor.Data.Entities
{
    // <summary>
    /// EF Core entity that represents the Claims table (simulated in-memory).
    /// </summary>
    public sealed class ClaimEntity
    {
        public int Id { get; set; }
        public string Provider { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string DiagnosisCode { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }
}
