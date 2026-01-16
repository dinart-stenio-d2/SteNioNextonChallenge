using Healthcare.Claims.Processor.Domain.Interfaces;
using Healthcare.Claims.Processor.SharedKernel.Domain;

namespace Healthcare.Claims.Processor.Domain.Entities
{
    // <summary>
    /// Aggregate root that coordinates claim processing.
    /// </summary>
    public sealed class ClaimsBatch : AggregateRoot<Guid>
    {
        private readonly List<Claim> _claims = new();

        public ClaimsBatch(Guid id) : base(id)
        {
        }

        public IReadOnlyCollection<Claim> Claims => _claims.AsReadOnly();

        public void AddClaims(IEnumerable<Claim> claims)
        {
            _claims.Clear();
            _claims.AddRange(claims);
        }

        /// <summary>
        /// Persists the batch (in-memory) and returns the processing summary.
        /// The repository is a Domain-owned abstraction implemented in the Data layer.
        /// </summary>
        public async Task<ClaimValidationSummary> ProcessAsync(IGenericRepository<Claim> repository, CancellationToken cancellationToken)
        {
            await repository.ClearAsync(cancellationToken);
            await repository.AddRangeAsync(_claims, cancellationToken);

            var persistedClaims = await repository.ListAsync(cancellationToken);

            var total = persistedClaims.Count;
            var valid = persistedClaims.Count(c => c.IsValid());
            var invalid = total - valid;
            var approvedTotal = persistedClaims
                .Where(c => c.IsValid() && c.IsApproved())
                .Sum(c => c.Amount);

            return new ClaimValidationSummary(total, valid, invalid, approvedTotal);
        }

        protected override FluentValidation.IValidator GetValidator()
        {
            // ClaimsBatch itself has no extra rules in this sample.
            return new FluentValidation.InlineValidator<ClaimsBatch>();
        }
    }
}
