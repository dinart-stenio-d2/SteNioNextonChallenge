using Healthcare.Claims.Processor.Application.Interfaces;
using Healthcare.Claims.Processor.Application.Services;
using Healthcare.Claims.Processor.Domain.Entities;
using Healthcare.Claims.Processor.Domain.Interfaces;
using MapsterMapper;
using Microsoft.Extensions.Logging.Abstractions;

namespace Healthcare.Claims.Processor.UnitTests.Builders
{
    public static class ClaimsValidationServiceBuilder
    {
        public static IClaimsValidationService Create(
            IGenericRepository<Claim> repository,
            IMapper mapper)
        {
            return new ClaimsValidationService(
                repository,
                mapper,
                NullLogger<ClaimsValidationService>.Instance);
        }
    }
}
