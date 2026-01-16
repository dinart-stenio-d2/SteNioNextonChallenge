using FluentValidation;

namespace Healthcare.Claims.Processor.SharedKernel.Domain
{
    /// <summary>
    /// Base type for aggregate roots.
    /// Provides a reusable validation entry point.
    /// </summary>
    public abstract class AggregateRoot<TId> : Entity<TId>
    {
        protected AggregateRoot(TId id) : base(id)
        {
        }

        /// <summary>
        /// Implementations should return the validator for the aggregate.
        /// </summary>
        protected abstract IValidator GetValidator();

    }
}
