namespace Healthcare.Claims.Processor.SharedKernel.Domain
{
    /// <summary>
    /// Base type for domain entities.
    /// </summary>
    public abstract class Entity<TId>
    {
        protected Entity(TId id)
        {
            Id = id;
        }

        public TId Id { get; }
    }
}
