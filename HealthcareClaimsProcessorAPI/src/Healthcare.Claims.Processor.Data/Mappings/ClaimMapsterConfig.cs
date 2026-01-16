using Healthcare.Claims.Processor.Data.Entities;
using Healthcare.Claims.Processor.Domain.Entities;
using Mapster;
using static Healthcare.Claims.Processor.Data.Mappings.MappingHelpers;

public static class ClaimMapsterConfig
{
    public static void Register(TypeAdapterConfig config)
    {
        config.NewConfig<ClaimEntity, Claim>()
            .Map(dest => dest.Id, src => src.Id)
            .Map(dest => dest.Provider, src => src.Provider)
            .Map(dest => dest.Amount, src => src.Amount)
            .Map(dest => dest.DiagnosisCode, src => src.DiagnosisCode)
            .Map(dest => dest.Status, src => ParseClaimStatus(src.Status))
            .ConstructUsing(src => new Claim(
                src.Id,
                src.Provider,
                src.Amount,
                src.DiagnosisCode,
                ParseClaimStatus(src.Status)
            ));

        config.NewConfig<Claim, ClaimEntity>()
            .Map(dest => dest.Id, src => src.Id)
            .Map(dest => dest.Provider, src => src.Provider)
            .Map(dest => dest.Amount, src => src.Amount)
            .Map(dest => dest.DiagnosisCode, src => src.DiagnosisCode)
            .Map(dest => dest.Status, src => src.Status.ToString());
    }
}

