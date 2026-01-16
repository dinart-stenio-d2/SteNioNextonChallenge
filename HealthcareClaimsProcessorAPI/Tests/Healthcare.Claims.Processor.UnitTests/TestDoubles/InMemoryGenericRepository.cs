using Healthcare.Claims.Processor.Domain.Interfaces;

namespace Healthcare.Claims.Processor.UnitTests.TestDoubles;

public sealed class InMemoryGenericRepository<T> : IGenericRepository<T>
    where T : class
{
    private readonly List<T> _store = new();
    public int Count => _store.Count;

    public IReadOnlyList<T> Snapshot() => _store.ToList();
    public Task ClearAsync(CancellationToken cancellationToken)
    {
        _store.Clear();
        return Task.CompletedTask;
    }

    public Task AddRangeAsync(IEnumerable<T> entities, CancellationToken cancellationToken)
    {
        _store.AddRange(entities);
        return Task.CompletedTask;
    }

    public Task<List<T>> ListAsync(CancellationToken cancellationToken)
    {
        return Task.FromResult(_store.ToList());
    }
}
