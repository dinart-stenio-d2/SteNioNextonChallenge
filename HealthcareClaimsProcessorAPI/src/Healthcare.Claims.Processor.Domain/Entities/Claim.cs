using FluentValidation;
using Healthcare.Claims.Processor.Domain.Entities.Validations;
using Healthcare.Claims.Processor.SharedKernel.Domain;

namespace Healthcare.Claims.Processor.Domain.Entities
{

    /// <summary>
    /// Claim aggregate root.
    /// </summary>
    public sealed class Claim : AggregateRoot<int>
    {
        public Claim(int id, string provider, decimal amount, string diagnosisCode, ClaimStatus status)
            : base(id)
        {
            Provider = provider;
            Amount = amount;
            DiagnosisCode = diagnosisCode;
            Status = status;
        }

        public string Provider { get; private set; }
        public decimal Amount { get; private set; }
        public string DiagnosisCode { get; private set; }
        public ClaimStatus Status { get; private set; }

        public bool IsApproved() => Status == ClaimStatus.Approved;

        /// <summary>
        /// Returns true when the claim passes the domain validation rules.
        /// </summary>
        public bool IsValid()
        {
            var validator = (IValidator<Claim>)GetValidator();
            return validator.Validate(this).IsValid;
        }

        protected override IValidator GetValidator() => new ClaimValidator();
    }

}
