using Healthcare.Claims.Processor.Domain.Entities;

namespace Healthcare.Claims.Processor.Data.Mappings
{
    internal static class MappingHelpers
    {
        public static ClaimStatus ParseClaimStatus(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return ClaimStatus.Pending;

            return Enum.TryParse<ClaimStatus>(value, ignoreCase: true, out var status)
                ? status
                : ClaimStatus.Pending;
        }
    }
}
