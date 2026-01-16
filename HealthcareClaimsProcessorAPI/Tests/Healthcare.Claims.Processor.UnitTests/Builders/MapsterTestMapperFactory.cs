using Healthcare.Claims.Processor.Application.AntiCorruption;
using Mapster;
using MapsterMapper;

namespace Healthcare.Claims.Processor.UnitTests.Builders
{
    public static class MapsterTestMapperFactory
    {
        public static IMapper CreateMapper()
        {
            var cfg = new TypeAdapterConfig();
            ClaimMapsterConfig.Register(cfg);
            ApiClaimMapsterConfig.Register(cfg);

            return new ServiceMapper(null, cfg);
        }
    }
}
