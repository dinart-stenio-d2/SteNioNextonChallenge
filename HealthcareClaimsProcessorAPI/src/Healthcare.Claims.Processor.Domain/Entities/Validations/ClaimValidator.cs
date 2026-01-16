namespace Healthcare.Claims.Processor.Domain.Entities.Validations
{
    using FluentValidation;



    /// <summary>
    /// Domain validation rules for the Claim aggregate.
    /// </summary>
    public sealed class ClaimValidator : AbstractValidator<Claim>
    {
        public ClaimValidator()
        {
            RuleFor(x => x.Amount)
                .GreaterThan(0m)
                .WithMessage("Claim amount must be greater than 0.");

            RuleFor(x => x.DiagnosisCode)
                .NotEmpty()
                .Matches("^[A-Za-z][0-9]{2,4}$")
                .WithMessage("Diagnosis code must start with a letter and have 2 to 4 digits (e.g., A01, B123).");
        }
    }

}
