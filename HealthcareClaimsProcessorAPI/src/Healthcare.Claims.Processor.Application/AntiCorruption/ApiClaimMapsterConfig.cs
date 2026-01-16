using Healthcare.Claims.Processor.Domain.Entities;
using Mapster;

namespace Healthcare.Claims.Processor.Application.AntiCorruption
{
    public static class ApiClaimMapsterConfig
    {
        public static void Register(TypeAdapterConfig config)
        {
            config.NewConfig<ApiClaimModel, Claim>()
                .Map(dest => dest.Status, src => ParseStatus(src.Status))
                .ConstructUsing(src => new Claim(
                    src.Id,
                    src.Provider,
                    src.Amount,
                    src.DiagnosisCode,
                    ParseStatus(src.Status)
                ));
        }

        private static ClaimStatus ParseStatus(string? value)
            => Enum.TryParse<ClaimStatus>(value, true, out var s) ? s : ClaimStatus.Pending;
    }
}
