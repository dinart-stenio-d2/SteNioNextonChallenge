namespace Healthcare.Claims.Processor.Domain.Interfaces
{
    // <summary>
    /// Generic repository contract owned by the Domain layer.
    /// Implementations live in the Data layer.
    /// </summary>
    public interface IGenericRepository<TAggregate>
        where TAggregate : class
    {
        Task AddRangeAsync(IEnumerable<TAggregate> entities, CancellationToken cancellationToken);
        Task<List<TAggregate>> ListAsync(CancellationToken cancellationToken);
        Task ClearAsync(CancellationToken cancellationToken);
    }
}
