using Healthcare.Claims.Processor.Domain.Interfaces;
using Mapster;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Healthcare.Claims.Processor.Data.Repositories
{
    /// <summary>
    /// EF Core based generic repository implementation.
    /// Uses Mapster as an Anti-Corruption Layer between persistence entities and Domain aggregates.
    /// </summary>
    public sealed class EfGenericRepository<TAggregate, TEntity>
        : IGenericRepository<TAggregate>
        where TAggregate : class
        where TEntity : class
    {
        private readonly DbContext _context;
        private readonly TypeAdapterConfig _mapsterConfig;
        private readonly ILogger<EfGenericRepository<TAggregate, TEntity>> _logger;

        public EfGenericRepository(
            DbContext context,
            TypeAdapterConfig mapsterConfig,
            ILogger<EfGenericRepository<TAggregate, TEntity>> logger)
        {
            _context = context;
            _mapsterConfig = mapsterConfig;
            _logger = logger;
        }

        public async Task AddRangeAsync(
            IEnumerable<TAggregate> entities,
            CancellationToken cancellationToken)
        {
            _logger.LogDebug(
                "Adding {Count} entities of type {AggregateType}",
                entities is ICollection<TAggregate> c ? c.Count : entities.Count(),
                typeof(TAggregate).Name);

            var set = _context.Set<TEntity>();
            var mapped = entities.Adapt<List<TEntity>>(_mapsterConfig);

            await set.AddRangeAsync(mapped, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation(
                "Successfully added {Count} entities of type {AggregateType}",
                mapped.Count,
                typeof(TAggregate).Name);
        }

        public async Task<List<TAggregate>> ListAsync(CancellationToken cancellationToken)
        {
            _logger.LogDebug(
                "Listing entities of type {AggregateType}",
                typeof(TAggregate).Name);

            var set = _context.Set<TEntity>();
            var allEntities = await set.AsNoTracking()
                                       .ToListAsync(cancellationToken);

            _logger.LogInformation(
                "Retrieved {Count} entities of type {AggregateType}",
                allEntities.Count,
                typeof(TAggregate).Name);

            return allEntities.Adapt<List<TAggregate>>(_mapsterConfig);
        }

        public async Task ClearAsync(CancellationToken cancellationToken)
        {
            _logger.LogWarning(
                "Clearing all entities of type {AggregateType}",
                typeof(TAggregate).Name);

            var set = _context.Set<TEntity>();
            set.RemoveRange(set);

            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation(
                "All entities of type {AggregateType} have been removed",
                typeof(TAggregate).Name);
        }
    }
}
