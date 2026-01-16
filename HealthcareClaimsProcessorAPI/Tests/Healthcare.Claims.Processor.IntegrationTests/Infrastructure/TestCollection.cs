using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Healthcare.Claims.Processor.IntegrationTests.Infrastructure
{
    [CollectionDefinition(nameof(ClaimsProcessorCollection))]
    public sealed class ClaimsProcessorCollection : ICollectionFixture<ClaimsProcessorFixture>
    {
    }
}