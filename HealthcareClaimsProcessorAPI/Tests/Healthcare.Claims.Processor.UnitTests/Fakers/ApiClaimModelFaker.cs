using Bogus;

namespace Healthcare.Claims.Processor.UnitTests.Fakers
{
    public sealed class ApiClaimModelFaker : Faker<ApiClaimModel>
    {
        private static readonly string[] Statuses = ["Pending", "Approved", "Rejected"];

        public ApiClaimModelFaker()
        {
            RuleFor(x => x.Id, f => f.Random.Int(1, 100_000));
            RuleFor(x => x.Provider, f => f.Company.CompanyName());
            RuleFor(x => x.Amount, f => f.Random.Decimal(0.01m, 5000m));
            RuleFor(x => x.DiagnosisCode, f => MakeDiagnosisCode(f)); 
            RuleFor(x => x.Status, f => f.PickRandom(Statuses));
        }

        public ApiClaimModelFaker WithInvalidAmount()
        {
            RuleFor(x => x.Amount, f => f.Random.Decimal(-5000m, 0m));
            return this;
        }

        public ApiClaimModelFaker WithInvalidDiagnosisCode()
        {
            
            RuleFor(x => x.DiagnosisCode, f => f.Random.String2(1, 6));
            return this;
        }

        public ApiClaimModelFaker WithStatus(string status)
        {
            RuleFor(x => x.Status, _ => status);
            return this;
        }

        private static string MakeDiagnosisCode(Faker f)
        {
            var letter = f.Random.Char('A', 'Z');
            var digitsCount = f.Random.Int(2, 4);
            var digits = f.Random.Number(0, (int)Math.Pow(10, digitsCount) - 1)
                .ToString()
                .PadLeft(digitsCount, '0');

            return $"{letter}{digits}";
        }
    }
}
